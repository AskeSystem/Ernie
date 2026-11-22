namespace Backend.Models;

public sealed class Serving
{
    public long Id { get; set; }
    public DateTime ServingTime { get; set; }
    public short ServingOrder { get; set; } = 1;
    public long RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public decimal PortionsConsumed { get; set; }
    public decimal ServingCaloriesKcal { get; set; }
    public decimal ServingProteinsG { get; set; }
    public decimal ServingFatsG { get; set; }
    public decimal ServingCarbohydratesG { get; set; }
}
