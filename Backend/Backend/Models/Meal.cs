using System.Text.Json.Serialization;

namespace Backend.Models;

public sealed class Meal
{
    [JsonIgnore]
    public int MealPlanId { get; set; }
    public int Id { get; set; }
    public string Type { get; set; } = "";
    public decimal Portions { get; set; } = 1;

    // A saved meal keeps its original values even if the recipe is edited or deleted.
    public long? RecipeId { get; set; }
    public string? RecipeName { get; set; }
    public Nutrition Nutrition { get; set; } = new();
    public string[] Warnings { get; set; } = [];
}
