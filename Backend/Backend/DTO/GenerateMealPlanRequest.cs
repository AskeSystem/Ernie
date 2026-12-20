using System.ComponentModel.DataAnnotations;
using Backend.Models;

namespace Backend.DTO;

// Older clients can narrow the selection by recipe ID. Profile and nutrition come from the server.
public sealed record GenerateMealPlanRequest(
    NutritionProfileInput? Profile = null, RecipeInput[]? Recipes = null, FoodInput[]? Foods = null);

public sealed record NutritionProfileInput(
    [Range(1, 6)] int MealsPerDay,
    [Required] NutritionTargets Targets,
    [Required] string[] DietaryPreferences,
    [Required] string[] Allergies,
    [Required] long[] AvoidedFoodIds);

public sealed record RecipeInput(long Id, [Required] IngredientInput[] Ingredients, [Required] string[] Tags,
    string? Name = null, int? Portions = null, int? Servings = null);

public sealed record IngredientInput(long FoodId, decimal Grams);
public sealed record AllergenInput([Required] string Name);
public sealed record FoodInput(long Id, decimal? Calories, decimal? Protein, decimal? Carbohydrates,
    decimal? Fat, [Required] AllergenInput[] Allergens, [Required] string[] DietaryLabels);
