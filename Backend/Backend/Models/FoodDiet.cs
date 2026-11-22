namespace Backend.Models;

public sealed class FoodDiet
{
    public long FoodId { get; set; }
    public Food Food { get; set; } = null!;
    public int DietId { get; set; }
    public Diet Diet { get; set; } = null!;
}
