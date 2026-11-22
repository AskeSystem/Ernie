namespace Backend.Models;

public sealed class RecipeTag
{
    public long RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public int TagId { get; set; }
    public Tag Tag { get; set; } = null!;
}
