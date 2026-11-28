namespace Backend.Models;

public sealed class NutritionProfile
{
    public int Id { get; set; }
    public int OwnerId { get; set; }
    public User Owner { get; set; }
    public decimal? DailyCaloriesTarget { get; set; }
    public decimal? DailyProteinsTargetG { get; set; }
    public decimal? DailyFatsTargetG { get; set; }
    public decimal? DailyCarbohydratesTargetG { get; set; }
    public UInt16 MealsPerDay { get; set; }
        
}