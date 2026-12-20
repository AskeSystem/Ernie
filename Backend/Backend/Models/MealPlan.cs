namespace Backend.Models;

public sealed class MealPlan
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateOnly Date { get; set; }
    public List<Meal> Meals { get; } = [];
    public NutritionTargets Targets { get; set; } = new();
    public DateTime? SavedAt { get; set; }
    public Guid Version { get; set; }
}
