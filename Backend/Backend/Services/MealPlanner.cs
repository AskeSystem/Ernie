using Backend.DTO;
using Backend.Models;

namespace Backend.Services;

internal sealed record RecipeOption(long Id, string? Name, string[] Tags, Nutrition PerPortion, string[] Warnings);

internal static class MealPlanner
{
    private sealed record Candidate(RecipeOption Recipe, decimal Portions, double Score);

    public static string[] GetMealTypes(int count) => count switch
    {
        1 => ["Lunch"],
        2 => ["Lunch", "Dinner"],
        3 => ["Breakfast", "Lunch", "Dinner"],
        4 => ["Breakfast", "Lunch", "Snack", "Dinner"],
        5 => ["Breakfast", "Morning snack", "Lunch", "Afternoon snack", "Dinner"],
        6 => ["Breakfast", "Morning snack", "Lunch", "Afternoon snack", "Dinner", "Evening snack"],
        _ => throw new ArgumentOutOfRangeException(nameof(count))
    };

    public static List<Meal> Generate(int count, NutritionTargets targets,
        IEnumerable<RecipeOption> recipes, CancellationToken ct)
    {
        var meals = new List<Meal>();
        var used = new HashSet<long>();
        foreach (var type in GetMealTypes(count))
        {
            ct.ThrowIfCancellationRequested();
            var total = NutritionCalculator.CalculateDay(meals);
            var remaining = count - meals.Count;
            var options = GetSuitableRecipes(recipes, type);
            var unused = options.Where(r => !used.Contains(r.Id)).ToList();
            var available = unused.Count > 0 ? unused : options;
            var candidates = available.Select(r => EvaluatePortions(r, targets, total, remaining));
            var selected = SelectCandidate(candidates);

            if (selected is not null) used.Add(selected.Recipe.Id);
            meals.Add(CreateMeal(meals.Count + 1, type, selected?.Recipe, selected?.Portions ?? 1));
        }
        return meals;
    }

    public static List<MealAlternative> GetAlternatives(IEnumerable<RecipeOption> recipes, string type,
        NutritionTargets targets, int count) =>
        GetSuitableRecipes(recipes, type)
            .Select(r => EvaluatePortions(r, targets, new Nutrition(), count))
            .OrderBy(c => c.Score).ThenBy(c => c.Recipe.Id)
            .Select(c => new MealAlternative(c.Recipe.Id, c.Recipe.Name!, c.Portions,
                NutritionCalculator.CalculateMeal(c.Recipe.PerPortion, c.Portions))).ToList();

    public static Meal CreateMeal(int id, string type, RecipeOption? recipe, decimal portions)
    {
        var meal = new Meal { Id = id, Type = type, Portions = portions };
        if (recipe is null) return meal;

        meal.RecipeId = recipe.Id;
        meal.RecipeName = recipe.Name;
        meal.Nutrition = NutritionCalculator.CalculateMeal(recipe.PerPortion, portions);
        meal.Warnings = CompatibilityChecker.MatchesMealType(recipe.Tags, type)
            ? recipe.Warnings
            : [.. recipe.Warnings, $"This recipe is not tagged for {type}."];
        return meal;
    }

    private static List<RecipeOption> GetSuitableRecipes(IEnumerable<RecipeOption> recipes, string type) =>
        recipes.Where(r => r.Warnings.Length == 0 && CompatibilityChecker.MatchesMealType(r.Tags, type)).ToList();

    private static Candidate EvaluatePortions(RecipeOption recipe, NutritionTargets targets,
        Nutrition total, int remaining)
    {
        if (targets is { Calories: null, Protein: null, Carbohydrates: null, Fat: null })
            return new(recipe, 1, 0);

        decimal bestPortions = 1;
        double bestScore = double.PositiveInfinity;
        for (decimal portions = 0.5m; portions <= 3; portions += 0.25m)
        {
            var meal = NutritionCalculator.CalculateMeal(recipe.PerPortion, portions);
            var score = CalculateScore(meal, targets, total, remaining);
            if (score < bestScore)
            {
                bestScore = score;
                bestPortions = portions;
            }
        }
        return new(recipe, bestPortions, bestScore);
    }

    private static double CalculateScore(Nutrition meal, NutritionTargets targets, Nutrition total, int remaining)
    {
        double Error(decimal actual, decimal? target, decimal current)
        {
            if (target is null) return 0;
            var desired = Math.Max(0, target.Value - current) / remaining;
            var difference = (double)((actual - desired) / Math.Max(1, target.Value));
            return difference * difference;
        }

        return Error(meal.Calories, targets.Calories, total.Calories)
             + Error(meal.Protein, targets.Protein, total.Protein)
             + Error(meal.Carbohydrates, targets.Carbohydrates, total.Carbohydrates)
             + Error(meal.Fat, targets.Fat, total.Fat);
    }

    // Only candidates close to the best score participate in the weighted draw.
    private static Candidate? SelectCandidate(IEnumerable<Candidate> candidates)
    {
        var ordered = candidates.OrderBy(c => c.Score).ToList();
        if (ordered.Count == 0) return null;

        var best = ordered[0].Score;
        var tolerance = Math.Max(best * 0.5, 0.01);
        var pool = ordered.TakeWhile(c => c.Score <= best + tolerance)
            .Select(c => (Choice: c, Weight: Math.Exp(-3 * (c.Score - best) / tolerance))).ToList();
        var draw = Random.Shared.NextDouble() * pool.Sum(c => c.Weight);
        foreach (var candidate in pool)
        {
            draw -= candidate.Weight;
            if (draw <= 0) return candidate.Choice;
        }
        return ordered[0];
    }
}
