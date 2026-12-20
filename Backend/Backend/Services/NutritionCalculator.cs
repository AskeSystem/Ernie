using Backend.Controllers;
using Backend.Models;
using Backend.DTO;

namespace Backend.Services;

internal static class NutritionCalculator
{
    public static Nutrition CalculateRecipe(Recipe recipe)
    {
        var total = RecipeNutrition.Total(recipe);
        return new(total.CaloriesKcal, total.ProteinsG, total.CarbohydratesG, total.FatsG);
    }

    public static Nutrition CalculateRecipe(IngredientInput[] ingredients, Dictionary<long, Nutrition> foods) =>
        Sum(ingredients.Select(i => CalculateMeal(foods[i.FoodId], i.Grams / 100m)));

    public static Nutrition CalculatePerPortion(Nutrition total, int portions) =>
        new(total.Calories / portions, total.Protein / portions,
            total.Carbohydrates / portions, total.Fat / portions);

    public static Nutrition CalculateMeal(Nutrition perPortion, decimal portions) =>
        new(perPortion.Calories * portions, perPortion.Protein * portions,
            perPortion.Carbohydrates * portions, perPortion.Fat * portions);

    public static Nutrition CalculateDay(IEnumerable<Meal> meals) => Sum(meals.Select(m => m.Nutrition));

    private static Nutrition Sum(IEnumerable<Nutrition> values)
    {
        decimal calories = 0, protein = 0, carbohydrates = 0, fat = 0;
        foreach (var value in values)
        {
            calories += value.Calories;
            protein += value.Protein;
            carbohydrates += value.Carbohydrates;
            fat += value.Fat;
        }
        return new(calories, protein, carbohydrates, fat);
    }
}
