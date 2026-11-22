namespace Backend.Models;

public sealed class User
{
    public int Id { get; set; }
    public required string Login { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public required string PasswordHash { get; set; }
    public NutritionProfile NutritionProfile { get; set; }
}
