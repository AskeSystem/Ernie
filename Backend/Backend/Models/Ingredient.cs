namespace Backend.Models;

public sealed class Ingredient
{
    public long Id { get; set; }
    public long FoodId { get; set; }
    public Food Food { get; set; } = null!;
    public long RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public decimal QuantityG { get; set; }
    public int IngredientOrder { get; set; }
}
