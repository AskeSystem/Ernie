namespace Backend.Models;

public sealed class UserAllergen
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int AllergenId { get; set; }
    public Allergen Allergen { get; set; } = null!;
}
