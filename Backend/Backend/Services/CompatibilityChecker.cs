using Backend.Controllers;
using Backend.Data;
using Backend.DTO;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

internal static class CompatibilityChecker
{
    public static bool MatchesMealType(IEnumerable<string> tags, string type)
    {
        var wanted = type.EndsWith("snack", StringComparison.OrdinalIgnoreCase) ? "snack" : type.ToLowerInvariant();
        var mealTags = tags.Select(t => t.Trim().ToLowerInvariant())
            .Where(t => t is "breakfast" or "lunch" or "dinner" or "snack").ToArray();
        return mealTags.Length == 0 || mealTags.Contains(wanted);
    }

    // Load only the user's active recipes. Preview and save need just the selected IDs.
    public static async Task<Dictionary<long, RecipeOption>> CheckCompatibility(
        ApplicationDbContext db, int userId, long[]? selected, CancellationToken ct)
    {
        var query = RecipeFields.ActiveRecipes(db).AsNoTracking().Where(r => r.OwnerId == userId);
        if (selected is not null) query = query.Where(r => selected.Contains(r.Id));
        var recipes = await query.Include(r => r.Ingredients).ThenInclude(i => i.Food).ToListAsync(ct);
        if (recipes.Count == 0) return [];

        var ids = recipes.Select(r => r.Id).ToArray();
        var foodIds = recipes.SelectMany(r => r.Ingredients).Select(i => i.FoodId).Distinct().ToArray();
        var tags = (await db.RecipeTags.Where(t => ids.Contains(t.RecipeId))
            .Select(t => new { t.RecipeId, t.Tag.Name }).ToListAsync(ct))
            .ToLookup(t => t.RecipeId, t => t.Name);
        var avoided = await db.AvoidedFoods.Where(a => a.UserId == userId)
            .Select(a => a.FoodId).ToHashSetAsync(ct);
        var allergens = (await db.FoodAllergens.Where(a => foodIds.Contains(a.FoodId) &&
                db.UserAllergens.Any(u => u.UserId == userId && u.AllergenId == a.AllergenId))
            .Select(a => new { a.FoodId, a.Allergen.Name, a.Presence }).ToListAsync(ct))
            .ToLookup(a => a.FoodId);
        var diets = await db.UserDiets.Where(d => d.UserId == userId)
            .Select(d => new { d.DietId, d.Diet.Name }).ToListAsync(ct);
        var labels = (await db.FoodDiets.Where(d => foodIds.Contains(d.FoodId))
            .Select(d => new { d.FoodId, d.DietId }).ToListAsync(ct))
            .Select(d => (d.FoodId, d.DietId)).ToHashSet();

        var result = new Dictionary<long, RecipeOption>();
        foreach (var recipe in recipes)
        {
            ct.ThrowIfCancellationRequested();
            if (recipe.NumberPortions < 1 || recipe.Ingredients.Count == 0 ||
                recipe.Ingredients.Any(i => i.QuantityG <= 0 || !ValidFood(i.Food))) continue;

            var warnings = new HashSet<string>();
            foreach (var food in recipe.Ingredients.Select(i => i.Food).DistinctBy(f => f.Id))
            {
                if (avoided.Contains(food.Id)) warnings.Add($"Avoided ingredient: {food.Name}.");
                foreach (var allergen in allergens[food.Id])
                {
                    var presence = allergen.Presence == "may_contain" ? "may contain" : "contains";
                    warnings.Add($"Allergy: {food.Name} {presence} {allergen.Name}.");
                }
                foreach (var diet in diets)
                    if (!labels.Contains((food.Id, diet.DietId)))
                        warnings.Add($"Diet: {food.Name} is missing the {diet.Name} label.");
            }

            var total = NutritionCalculator.CalculateRecipe(recipe);
            var perPortion = NutritionCalculator.CalculatePerPortion(total, recipe.NumberPortions);
            result.Add(recipe.Id, new(recipe.Id, recipe.Name, tags[recipe.Id].ToArray(),
                perPortion, warnings.Order().ToArray()));
        }
        return result;
    }

    // The full-body generation endpoint is a calculator only. Saving always reads PostgreSQL.
    public static IEnumerable<RecipeOption> CheckCompatibility(
        NutritionProfileInput profile, RecipeInput[] recipes, FoodInput[] foods)
    {
        static HashSet<string> Names(string[] names) =>
            names.OfType<string>().Select(n => n.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var avoided = profile.AvoidedFoodIds.ToHashSet();
        var allergies = Names(profile.Allergies);
        var diets = Names(profile.DietaryPreferences);
        var allowed = new Dictionary<long, Nutrition>();

        foreach (var food in foods.OfType<FoodInput>())
        {
            if (food.Id <= 0 || avoided.Contains(food.Id) || food.Allergens is null || food.DietaryLabels is null)
                continue;
            if (food.Allergens.Any(a => a?.Name is null || allergies.Contains(a.Name.Trim())) ||
                !diets.IsSubsetOf(Names(food.DietaryLabels))) continue;
            if (food is { Calories: >= 0, Protein: >= 0, Carbohydrates: >= 0, Fat: >= 0 })
                allowed.TryAdd(food.Id, new(food.Calories.Value, food.Protein.Value,
                    food.Carbohydrates.Value, food.Fat.Value));
        }

        foreach (var recipe in recipes.OfType<RecipeInput>())
        {
            var portions = recipe.Portions ?? recipe.Servings ?? 0;
            if (recipe.Id <= 0 || portions < 1 || recipe.Tags is null || recipe.Ingredients is not { Length: > 0 })
                continue;
            if (recipe.Ingredients.Any(i => i is null || i.Grams <= 0 || !allowed.ContainsKey(i.FoodId)))
                continue;

            var total = NutritionCalculator.CalculateRecipe(recipe.Ingredients, allowed);
            yield return new(recipe.Id, recipe.Name, recipe.Tags.OfType<string>().ToArray(),
                NutritionCalculator.CalculatePerPortion(total, portions), []);
        }
    }

    private static bool ValidFood(Food food) => food.CaloriesKcalPer100g >= 0 &&
        food.ProteinsGPer100g >= 0 && food.FatsGPer100g >= 0 && food.CarbohydratesGPer100g >= 0;
}
