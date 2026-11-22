namespace Backend.Models;

public sealed class AvoidedFood
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public long FoodId { get; set; }
    public Food Food { get; set; } = null!;
}
