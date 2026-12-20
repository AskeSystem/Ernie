using System.Data;
using Backend.Controllers;
using Backend.Data;
using Backend.DTO;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public sealed class MealPlanService(ApplicationDbContext db)
{
    public Task<List<SavedMealPlan>> GetPlans(int userId, CancellationToken ct) =>
        db.MealPlans.AsNoTracking().Where(p => p.UserId == userId)
            .OrderByDescending(p => p.Date)
            .Select(p => new SavedMealPlan(p.Id, p.Date, p.SavedAt, p.Version, p.Meals.Count)).ToListAsync(ct);

    public async Task<ActionResult<MealPlanDto>> GetPlan(int userId, DateOnly date, CancellationToken ct)
    {
        var plan = await db.MealPlans.AsNoTracking().Include(p => p.Meals)
            .SingleOrDefaultAsync(p => p.UserId == userId && p.Date == date, ct);
        if (plan is null) return new NotFoundResult();

        // Read the saved snapshot without consulting today's recipes or profile.
        return Overview(date, plan.Meals.OrderBy(m => m.Id).ToList(), plan.Targets, plan.Version, plan.Id, plan.SavedAt);
    }

    public async Task<ActionResult<MealPlanDto>> Generate(int userId, DateOnly date,
        GenerateMealPlanRequest? request, CancellationToken ct)
    {
        var current = await GetProfile(userId, ct);
        if (current is null) return MissingProfile();

        // Older clients send a full draft. Only use it to narrow the user's saved collection.
        long[]? selected = null;
        if (request is not null and not { Profile: null, Recipes: null, Foods: null })
        {
            if (request.Profile is null || request.Recipes is null || request.Foods is null)
                return new BadRequestObjectResult("Supply profile, recipes and foods together or leave the body empty.");
            if (request.Profile.Targets is not { Calories: >= 0, Protein: >= 0, Carbohydrates: >= 0, Fat: >= 0 })
                return new BadRequestObjectResult("Provide four non-negative nutrition targets.");
            if (request.Recipes.Any(r => r is null || r.Id <= 0))
                return new BadRequestObjectResult("Select valid recipe IDs.");
            selected = request.Recipes.Select(r => r.Id).Distinct().ToArray();
        }

        // Always check ownership, nutrition and restrictions against PostgreSQL, including for drafts.
        var recipes = await CompatibilityChecker.CheckCompatibility(db, userId, selected, ct);
        if (selected is not null && recipes.Count != selected.Length)
            return new BadRequestObjectResult("Select your own available recipes with valid ingredients and nutrition.");
        var targets = Targets(current);
        var meals = MealPlanner.Generate(current.MealsPerDay, targets, recipes.Values, ct);
        var plan = Overview(date, meals, targets);
        if (plan.IsComplete) return plan;

        // Only report exclusions from this user's recipes. Do not select a conflicting recipe.
        string reason;
        if (recipes.Count == 0)
        {
            var hasRecipes = await RecipeFields.ActiveRecipes(db).AnyAsync(r => r.OwnerId == userId, ct);
            reason = hasRecipes
                ? "No usable recipes. Check the portions, ingredients, quantities and nutrition of your recipes."
                : "This account has no active recipes. Create a recipe first.";
        }
        else
        {
            var missing = meals.Where(m => m.RecipeId is null).Select(m => m.Type);
            var groups = missing.GroupBy(type => ExplainMissingMeal(type, recipes.Values));
            reason = string.Join(" ", groups.Select(group => $"{string.Join(", ", group)}: {group.Key}"));
        }
        return plan with { Notice = reason + " " + plan.Notice };
    }

    private static string ExplainMissingMeal(string type, IEnumerable<RecipeOption> recipes)
    {
        var matching = recipes.Where(r => CompatibilityChecker.MatchesMealType(r.Tags, type)).ToList();
        if (matching.Count == 0)
            return "No recipe matches the meal type. Check your meal tags.";

        var examples = matching.SelectMany(r => r.Warnings.Select(w => $"{r.Name}: {w}")).Distinct().Take(2);
        return "No matching recipe meets your preferences. " + string.Join(" ", examples);
    }

    public async Task<ActionResult<List<MealAlternative>>> GetAlternatives(int userId, string? type, CancellationToken ct)
    {
        type = type?.Trim().ToLowerInvariant();
        if (type is "morning snack" or "afternoon snack" or "evening snack") type = "snack";
        if (type is not ("breakfast" or "lunch" or "dinner" or "snack"))
            return new BadRequestObjectResult("Select breakfast, lunch, dinner or snack.");

        var profile = await GetProfile(userId, ct);
        if (profile is null) return MissingProfile();
        var recipes = await CompatibilityChecker.CheckCompatibility(db, userId, null, ct);
        return MealPlanner.GetAlternatives(recipes.Values, type, Targets(profile), profile.MealsPerDay);
    }

    public async Task<ActionResult<MealPlanDto>> Preview(int userId, DateOnly date, MealPlanRequest request, CancellationToken ct)
    {
        var profile = await GetProfile(userId, ct);
        if (profile is null) return MissingProfile();
        var types = MealPlanner.GetMealTypes(profile.MealsPerDay);
        if (request.Meals.Count > types.Length)
            return new BadRequestObjectResult($"Your profile allows {types.Length} meals per day.");

        var ids = request.Meals.Where(m => m.RecipeId.HasValue).Select(m => m.RecipeId!.Value).Distinct().ToArray();
        var recipes = await CompatibilityChecker.CheckCompatibility(db, userId, ids, ct);
        if (recipes.Count != ids.Length)
            return new BadRequestObjectResult("Select your own available recipes with valid ingredients and nutrition.");

        var meals = new List<Meal>();
        for (int i = 0; i < types.Length; i++)
        {
            var choice = request.Meals.ElementAtOrDefault(i);
            var recipe = choice?.RecipeId is long id ? recipes[id] : null;
            meals.Add(MealPlanner.CreateMeal(i + 1, types[i], recipe, choice?.Portions ?? 1));
        }
        return Overview(date, meals, Targets(profile), request.Version);
    }

    public async Task<ActionResult<MealPlanDto>> SavePlan(int userId, DateOnly date, MealPlanRequest request, CancellationToken ct)
    {
        // Recalculate from the user's recipes before saving. Never trust client-supplied totals.
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        var preview = await Preview(userId, date, request, ct);
        if (preview.Result is not null) return preview.Result;
        var draft = preview.Value!;
        if (!draft.IsComplete)
            return new BadRequestObjectResult("Assign a recipe to every meal before saving.");

        var plan = await db.MealPlans.SingleOrDefaultAsync(p => p.UserId == userId && p.Date == date, ct);
        if (plan?.Version != request.Version)
            return new ConflictObjectResult(new
            {
                message = "Reload the saved day and confirm the overwrite with its current version.",
                currentVersion = plan?.Version
            });
        if (draft.HasWarnings && !request.ConfirmWarnings)
            return new ConflictObjectResult(new
            {
                message = "Review the warnings before setting confirmWarnings to true.",
                plan = draft
            });

        if (plan is null)
        {
            plan = new MealPlan { UserId = userId, Date = date };
            db.MealPlans.Add(plan);
        }
        else
        {
            // Replace the meals atomically while keeping the plan's ID.
            await db.Meals.Where(m => m.MealPlanId == plan.Id).ExecuteDeleteAsync(ct);
        }

        plan.Meals.AddRange(draft.Meals);
        plan.Targets = draft.Targets;
        plan.Version = Guid.NewGuid();
        // Match PostgreSQL timestamp precision in both the save and read responses.
        var now = DateTime.UtcNow;
        plan.SavedAt = now.AddTicks(-(now.Ticks % TimeSpan.TicksPerMicrosecond));
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return draft with { Id = plan.Id, Version = plan.Version, SavedAt = plan.SavedAt };
    }

    public async Task<bool> DeletePlan(int userId, DateOnly date, CancellationToken ct) =>
        await db.MealPlans.Where(p => p.UserId == userId && p.Date == date).ExecuteDeleteAsync(ct) == 1;

    private Task<NutritionProfile?> GetProfile(int userId, CancellationToken ct) =>
        db.NutritionProfiles.AsNoTracking().SingleOrDefaultAsync(
            p => p.OwnerId == userId && p.MealsPerDay >= 1 && p.MealsPerDay <= 6, ct);

    private static BadRequestObjectResult MissingProfile() =>
        new("Create a nutrition profile and set mealsPerDay between 1 and 6.");

    // Older profiles can still have NULL targets. Use the same defaults as GET /api/profile.
    private static NutritionTargets Targets(NutritionProfile profile) =>
        new(profile.DailyCaloriesTarget ?? 0m, profile.DailyProteinsTargetG ?? 0m,
            profile.DailyCarbohydratesTargetG ?? 0m, profile.DailyFatsTargetG ?? 0m);

    private static MealPlanDto Overview(DateOnly date, List<Meal> meals, NutritionTargets targets,
        Guid? version = null, int? id = null, DateTime? savedAt = null)
    {
        var total = NutritionCalculator.CalculateDay(meals);
        var goals = GoalComparator.CompareTargets(total, targets);
        const string notice = "Nutrition estimates are not medical advice. Check ingredients and allergens before use.";
        var partial = meals.Any(m => m.RecipeId is null);
        return new(id, date, meals, total, targets, goals, savedAt, version,
            partial ? "Partial totals. Some meals are unassigned. " + notice : notice);
    }
}
