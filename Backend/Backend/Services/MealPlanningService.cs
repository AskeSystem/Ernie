using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading;

namespace Backend.Services.MealPlanning;

public static class MealPlanningService
{
    public static GeneratedMealPlan GenerateMealPlan(
        DateOnly date, PlannerProfile profile, PlannerRecipe[] recipes, PlannerFood[] foods,
        Random? random = null, CancellationToken ct = default)
    {
        random ??= Random.Shared;
        var mealTypes = GetMealTypes(profile.MealsPerDay);
        var options = PrepareRecipes(recipes, foods, profile, ct);
        var usedIds = new HashSet<long>();
        var meals = new List<PlannedMeal>();
        var total = new Nutrition();

        foreach (var type in mealTypes)
        {
            ct.ThrowIfCancellationRequested();
            int position = meals.Count + 1;
            int remaining = mealTypes.Length - meals.Count;
            var target = RemainingPerMeal(profile.Targets, total, remaining);

            var choices = options.Where(recipe => recipe.Matches(type))
                .Select(recipe => BestPortion(recipe, target, profile.Targets));
            var choice = PickRecipe(choices, usedIds, random);
            if (choice == null)
            {
                meals.Add(new PlannedMeal(position, type, null, 1));
                continue;
            }

            meals.Add(new PlannedMeal(position, type, choice.Recipe.Id, choice.Portions));
            usedIds.Add(choice.Recipe.Id);
            total = total.Add(choice.Recipe.PerServing, choice.Portions);
        }

        return new GeneratedMealPlan(date, meals);
    }

    private static string[] GetMealTypes(int count) => count switch
    {
        1 => ["Lunch"],
        2 => ["Lunch", "Dinner"],
        3 => ["Breakfast", "Lunch", "Dinner"],
        4 => ["Breakfast", "Lunch", "Snack", "Dinner"],
        5 => ["Breakfast", "Morning snack", "Lunch", "Afternoon snack", "Dinner"],
        6 => ["Breakfast", "Morning snack", "Lunch", "Afternoon snack", "Dinner", "Evening snack"],
        _ => []
    };

    private static Dictionary<long, Nutrition> FilterFoods(
        PlannerFood[] foods, PlannerProfile profile, CancellationToken ct)
    {
        var avoided = profile.AvoidedFoodIds.ToHashSet();
        var allergies = NameSet(profile.Allergies);
        var diets = NameSet(profile.DietaryPreferences);
        var allowed = new Dictionary<long, Nutrition>();

        foreach (var food in foods.Where(f => f != null).DistinctBy(f => f.Id))
        {
            ct.ThrowIfCancellationRequested();
            if (avoided.Contains(food.Id) || food.Allergens == null || food.DietaryLabels == null)
                continue;

            if (food.Allergens.Any(a => a?.Name == null || allergies.Contains(a.Name.Trim())))
                continue;

            if (!diets.IsSubsetOf(NameSet(food.DietaryLabels)))
                continue;

            if (!ValidAmount(food.Calories) || !ValidAmount(food.Protein) ||
                !ValidAmount(food.Carbohydrates) || !ValidAmount(food.Fat))
                continue;

            allowed.Add(food.Id, new Nutrition(
                food.Calories.Value, food.Protein.Value, food.Carbohydrates.Value, food.Fat.Value));
        }

        return allowed;
    }

    private static bool ValidAmount([NotNullWhen(true)] double? value) =>
        value.HasValue && value.Value >= 0 && double.IsFinite(value.Value);

    private static HashSet<string> NameSet(string[] names) =>
        names.Where(name => name != null).Select(name => name.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);

    private static List<RecipeOption> PrepareRecipes(
        PlannerRecipe[] recipes, PlannerFood[] foods, PlannerProfile profile, CancellationToken ct)
    {
        var allowedFoods = FilterFoods(foods, profile, ct);
        var options = new List<RecipeOption>();
        foreach (var recipe in recipes)
        {
            ct.ThrowIfCancellationRequested();
            if (recipe?.Tags == null || recipe.Ingredients == null || recipe.Ingredients.Length == 0)
                continue;
            if (recipe.Servings < 1 || !double.IsInteger(recipe.Servings))
                continue;

            var perServing = CalculatePerServing(recipe, allowedFoods);
            if (perServing == null)
                continue;

            var tags = NameSet(recipe.Tags);
            tags.IntersectWith(["breakfast", "lunch", "dinner", "snack"]);
            options.Add(new RecipeOption(recipe.Id, tags, perServing.Value));
        }
        return options;
    }

    private static Nutrition? CalculatePerServing(PlannerRecipe recipe, Dictionary<long, Nutrition> foods)
    {
        var total = new Nutrition();
        foreach (var item in recipe.Ingredients)
        {
            if (item == null || item.Grams <= 0 || !double.IsFinite(item.Grams))
                return null;
            if (!foods.TryGetValue(item.FoodId, out var food))
                return null;

            total = total.Add(food, item.Grams / 100);
        }

        return new Nutrition(total.Calories / recipe.Servings, total.Protein / recipe.Servings,
            total.Carbs / recipe.Servings, total.Fat / recipe.Servings);
    }

    private static Nutrition RemainingPerMeal(NutritionTargets daily, Nutrition total, int remaining) =>
        new(
            Math.Max(0, daily.Calories - total.Calories) / remaining,
            Math.Max(0, daily.Protein - total.Protein) / remaining,
            Math.Max(0, daily.Carbohydrates - total.Carbs) / remaining,
            Math.Max(0, daily.Fat - total.Fat) / remaining);

    private static Choice BestPortion(RecipeOption recipe, Nutrition target, NutritionTargets daily)
    {
        var serving = recipe.PerServing;
        double bestScore = double.PositiveInfinity;
        double bestPortions = 1;

        for (double portions = 0.5; portions <= 3; portions += 0.25)
        {
            double score =
                SquaredError(serving.Calories * portions, target.Calories, daily.Calories) +
                SquaredError(serving.Protein * portions, target.Protein, daily.Protein) +
                SquaredError(serving.Carbs * portions, target.Carbs, daily.Carbohydrates) +
                SquaredError(serving.Fat * portions, target.Fat, daily.Fat);

            if (score < bestScore)
            {
                bestScore = score;
                bestPortions = portions;
            }
        }
        return new Choice(recipe, bestPortions, bestScore);
    }

    private static double SquaredError(double actual, double target, double daily)
    {
        double difference = (actual - target) / Math.Max(daily, 1);
        return difference * difference;
    }

    private static Choice? PickRecipe(IEnumerable<Choice> choices, HashSet<long> usedIds, Random random)
    {
        var valid = choices.Where(c => double.IsFinite(c.Score)).ToList();
        if (valid.Count == 0)
            return null;

        var unused = valid.Where(c => !usedIds.Contains(c.Recipe.Id)).ToList();
        var available = unused.Count > 0 ? unused : valid;
        return WeightedDraw(available, random);
    }

    private static Choice WeightedDraw(List<Choice> choices, Random random)
    {
        var ordered = choices.OrderBy(c => c.Score).ToList();
        double best = ordered[0].Score;
        double limit = best + Math.Max(best * 0.5, 0.01);

        var pool = ordered.TakeWhile(c => c.Score <= limit)
            .Select(c => new
            {
                Choice = c,
                Weight = Math.Exp(-3 * (c.Score - best) / (limit - best))
            })
            .ToList();

        double draw = random.NextDouble() * pool.Sum(item => item.Weight);
        foreach (var item in pool)
        {
            draw -= item.Weight;
            if (draw <= 0)
                return item.Choice;
        }
        return ordered[0];
    }

    private sealed record Choice(RecipeOption Recipe, double Portions, double Score);

    private sealed record RecipeOption(long Id, HashSet<string> Tags, Nutrition PerServing)
    {
        public bool Matches(string type)
        {
            var tag = type.EndsWith("snack", StringComparison.OrdinalIgnoreCase) ? "snack" : type;
            return Tags.Count == 0 || Tags.Contains(tag);
        }
    }

    private readonly record struct Nutrition(double Calories, double Protein, double Carbs, double Fat)
    {
        public Nutrition Add(Nutrition item, double amount) => new(
            Calories + item.Calories * amount,
            Protein + item.Protein * amount,
            Carbs + item.Carbs * amount,
            Fat + item.Fat * amount);
    }
}

public sealed record GenerateMealPlanRequest(
    [Required] PlannerProfile Profile,
    [Required] PlannerRecipe[] Recipes,
    [Required] PlannerFood[] Foods);

public sealed record PlannerProfile(
    [Range(1, 6)] int MealsPerDay,
    [Required] NutritionTargets Targets,
    [Required] string[] DietaryPreferences,
    [Required] string[] Allergies,
    [Required] long[] AvoidedFoodIds);

public sealed record NutritionTargets(
    [property: JsonRequired] [Range(0, double.MaxValue)] double Calories,
    [property: JsonRequired] [Range(0, double.MaxValue)] double Protein,
    [property: JsonRequired] [Range(0, double.MaxValue)] double Carbohydrates,
    [property: JsonRequired] [Range(0, double.MaxValue)] double Fat);

public sealed record PlannerFood(
    [property: JsonRequired] long Id,
    double? Calories, double? Protein, double? Carbohydrates, double? Fat,
    [Required] PlannerAllergen[] Allergens,
    [Required] string[] DietaryLabels);

public sealed record PlannerAllergen([Required] string Name);

public sealed record PlannerRecipe(
    [property: JsonRequired] long Id,
    double Servings,
    [Required] PlannerIngredient[] Ingredients,
    [Required] string[] Tags);

public sealed record PlannerIngredient([property: JsonRequired] long FoodId, double Grams);

public sealed record GeneratedMealPlan(DateOnly Date, List<PlannedMeal> Meals);
public sealed record PlannedMeal(int Id, string MealType, long? RecipeId, double Portions);
