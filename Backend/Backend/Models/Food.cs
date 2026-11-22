using Backend.DTO;

namespace Backend.Models;

public sealed class Food
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public string? ImageLink { get; set; }
    public short CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public decimal ProteinsGPer100g { get; set; }
    public decimal FatsGPer100g { get; set; }
    public decimal CarbohydratesGPer100g { get; set; }
    public decimal CaloriesKcalPer100g { get; set; }


    public NutritionData GetNutritionData()
    {
        return new NutritionData
        {
            ProteinsGPer100g = ProteinsGPer100g,
            FatsGPer100g = FatsGPer100g,
            CaloriesKcalPer100g = CaloriesKcalPer100g,
            CarbohydratesGPer100g = CarbohydratesGPer100g
        };
    }
}
