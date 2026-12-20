using System.ComponentModel.DataAnnotations;
using Backend.Models;

namespace Backend.DTO;

public sealed record MealChoice(long? RecipeId,
    [Range(typeof(decimal), "0.001", "9999999.999", ParseLimitsInInvariantCulture = true)] decimal Portions);

public sealed record MealPlanRequest([Required, MinLength(1), MaxLength(6)] List<MealChoice> Meals,
    Guid? Version = null, bool ConfirmWarnings = false) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Meals is not null && Meals.Any(m => m is null || m.RecipeId is <= 0 ||
            decimal.Round(m.Portions, 3) != m.Portions))
            yield return new ValidationResult(
                "Use a positive recipe ID or null, and portions with up to three decimal places.", [nameof(Meals)]);
    }
}

public sealed record SavedMealPlan(int Id, DateOnly Date, DateTime? SavedAt, Guid Version, int MealCount);
public sealed record MealAlternative(long RecipeId, string RecipeName, decimal Portions, Nutrition Nutrition);
public sealed record GoalResult(decimal Actual, decimal? Target, string Status);
public sealed record GoalResults(GoalResult Calories, GoalResult Protein, GoalResult Carbohydrates, GoalResult Fat);

public sealed record MealPlanDto(int? Id, DateOnly Date, List<Meal> Meals, Nutrition TotalNutrition,
    NutritionTargets Targets, GoalResults Goals, DateTime? SavedAt, Guid? Version, string Notice)
{
    public bool IsComplete => Meals.Count > 0 && Meals.All(m => m.RecipeId.HasValue);
    public bool HasWarnings => Meals.Any(m => m.Warnings.Length > 0);
}
