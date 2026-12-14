namespace Backend.Models;

public sealed class User
{
    public int Id { get; set; }
    public required Guid SupabaseUserId { get; set; }
    public required string Login { get; set; }
    public required string Role { get; set; }

    public NutritionProfile NutritionProfile { get; set; } = null!;
}