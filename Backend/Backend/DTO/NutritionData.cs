namespace Backend.DTO;

public struct NutritionData
{
    private decimal _weight = 100.0M; // grams

    public NutritionData()
    {
        ProteinsGPer100g = 0;
        FatsGPer100g = 0;
        CarbohydratesGPer100g = 0;
        CaloriesKcalPer100g = 0;
    }

    public decimal ProteinsGPer100g { get; set; }
    public decimal FatsGPer100g { get; set; }
    public decimal CarbohydratesGPer100g { get; set; }
    public decimal CaloriesKcalPer100g { get; set; }

    public static NutritionData operator +(NutritionData left, NutritionData right) =>
        new NutritionData
        {
            ProteinsGPer100g = left.ProteinsGPer100g + right.ProteinsGPer100g,
            FatsGPer100g = left.FatsGPer100g + right.FatsGPer100g,
            CarbohydratesGPer100g = left.CarbohydratesGPer100g + right.CarbohydratesGPer100g,
            CaloriesKcalPer100g = left.CaloriesKcalPer100g + right.CaloriesKcalPer100g
        };

    public static NutritionData operator -(NutritionData left, NutritionData right) =>
        new NutritionData
        {
            ProteinsGPer100g = left.ProteinsGPer100g - right.ProteinsGPer100g,
            FatsGPer100g = left.FatsGPer100g - right.FatsGPer100g,
            CarbohydratesGPer100g = left.CarbohydratesGPer100g - right.CarbohydratesGPer100g,
            CaloriesKcalPer100g = left.CaloriesKcalPer100g - right.CaloriesKcalPer100g
        };

    public static NutritionData operator *(NutritionData value, decimal scalar) =>
        new NutritionData
        {
            ProteinsGPer100g = value.ProteinsGPer100g * scalar,
            FatsGPer100g = value.FatsGPer100g * scalar,
            CarbohydratesGPer100g = value.CarbohydratesGPer100g * scalar,
            CaloriesKcalPer100g = value.CaloriesKcalPer100g * scalar
        };

    public static NutritionData operator *(decimal scalar, NutritionData value) =>
        value * scalar;

    public NutritionData PerGrams(decimal grams) =>
        new NutritionData
        {
            ProteinsGPer100g = this.ProteinsGPer100g / _weight * grams,
            FatsGPer100g = this.FatsGPer100g / _weight * grams,
            CarbohydratesGPer100g = this.CarbohydratesGPer100g / _weight * grams,
            CaloriesKcalPer100g = this.CaloriesKcalPer100g / _weight * grams
        };

    public void SetWeight(decimal weight)
    {
        ProteinsGPer100g = ProteinsGPer100g / _weight * weight;
        FatsGPer100g = FatsGPer100g / _weight * weight;
        CarbohydratesGPer100g = CarbohydratesGPer100g / _weight * weight;
        CaloriesKcalPer100g = CaloriesKcalPer100g / _weight * weight;
        _weight = weight;
    }
}