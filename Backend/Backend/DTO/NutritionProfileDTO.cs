using System.ComponentModel.DataAnnotations;

namespace Backend.DTO;

public sealed record NutritionProfileDto(
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    decimal? DailyCaloriesTarget,
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    decimal? DailyProteinsTargetG,
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    decimal? DailyFatsTargetG,
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    decimal? DailyCarbohydratesTargetG,
    UInt16  MealsPerDay
);