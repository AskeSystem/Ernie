namespace Backend.Models;

public sealed record Nutrition(decimal Calories, decimal Protein, decimal Carbohydrates, decimal Fat)
{
    public Nutrition() : this(0, 0, 0, 0) { }
}

// An unset profile target is different from an explicit zero.
public sealed record NutritionTargets(decimal? Calories, decimal? Protein, decimal? Carbohydrates, decimal? Fat)
{
    public NutritionTargets() : this(null, null, null, null) { }
}
