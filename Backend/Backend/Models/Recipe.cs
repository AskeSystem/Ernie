using Backend.DTO;

namespace Backend.Models;

public sealed class Recipe
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public string? ImageLink { get; set; }
    public required string PreparationSteps { get; set; }
    public int NumberPortions { get; set; }
    public int OwnerId { get; set; }
    public User Owner { get; set; } = null!;
    public List<Ingredient> Ingredients { get; } = new List<Ingredient>();


    public decimal GetWeight()
    {
        decimal weight = 0;
        Ingredients.ForEach(i => weight += i.QuantityG);
        return weight;
    }

    public NutritionData GetNutritionData()
    {
        NutritionData nd = new NutritionData();
        foreach (var ingredient in Ingredients)
        {
            nd += ingredient.Food.GetNutritionData().PerGrams(ingredient.QuantityG);
        }
        return nd;
    }
    
    public NutritionData GetNutritionData(decimal weight)
    {
        var total = GetNutritionData();
        var recipeWeight = GetWeight();
        if (recipeWeight == 0) return total;
        total.SetWeight(recipeWeight);
        return total.PerGrams(weight);
    }
    
}
