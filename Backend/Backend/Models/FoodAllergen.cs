namespace Backend.Models;

public sealed class FoodAllergen
{
    public long FoodId { get; set; }
    public Food Food { get; set; } = null!;
    public int AllergenId { get; set; }
    public Allergen Allergen { get; set; } = null!;
    public string Presence { get; set; } = "contains";
}
