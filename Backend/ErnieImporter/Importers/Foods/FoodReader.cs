using System.Text.Json;

namespace ErnieImporter.Importers.Foods;

internal sealed record FoodRow(int FdcId, string Name, string Category,
    decimal Protein, decimal Fat, decimal Carbs, decimal Kcal);

internal sealed record ReviewItem(int FdcId, string Name, string Category, string Action,
    decimal? Protein, decimal? Fat, decimal? OriginalCarbs, decimal? Kcal);

internal sealed class ImportPlan
{
    public int Total { get; set; }
    public int Adjustments { get; set; }
    public List<FoodRow> Rows { get; } = [];
    public List<ReviewItem> Review { get; } = [];
}

internal static class FoodReader
{
    // FoodData Central Foundation Foods reports these values per 100 g.
    private const int Protein = 1003, Fat = 1004, Carbs = 1005;
    private const int Energy = 1008, General = 2047, Specific = 2048;

    public static ImportPlan Read(string path, bool strict)
    {
        using var stream = File.OpenRead(path);
        using var json = JsonDocument.Parse(stream);
        var plan = new ImportPlan();
        var seen = new HashSet<(string Name, string Category)>();
        foreach (var food in json.RootElement.GetProperty("FoundationFoods").EnumerateArray())
        {
            plan.Total++;
            int id = food.GetProperty("fdcId").GetInt32();
            string name = food.GetProperty("description").GetString()?.Trim() ?? "";
            string category = food.GetProperty("foodCategory").GetProperty("description").GetString()?.Trim() ?? "";
            var values = new Dictionary<int, decimal?>();

            foreach (var item in food.GetProperty("foodNutrients").EnumerateArray())
            {
                var nutrient = item.GetProperty("nutrient");
                int key = nutrient.GetProperty("id").GetInt32();
                string? unit = key switch
                {
                    Protein or Fat or Carbs => "g",
                    Energy or Specific or General => "kcal",
                    _ => null
                };
                if (unit is null || !item.TryGetProperty("amount", out var amount)
                    || amount.ValueKind == JsonValueKind.Null) continue;
                if (!string.Equals(nutrient.GetProperty("unitName").GetString(), unit, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"FDC {id}, nutrient {key}: expected {unit}.");
                values.Add(key, amount.GetDecimal());
            }

            var protein = values.GetValueOrDefault(Protein);
            var fat = values.GetValueOrDefault(Fat);
            var carbs = values.GetValueOrDefault(Carbs);
            var kcal = values.GetValueOrDefault(Energy)
                       ?? values.GetValueOrDefault(Specific)
                       ?? values.GetValueOrDefault(General);

            void Review(string action) =>
                plan.Review.Add(new(id, name, category, action, protein, fat, carbs, kcal));

            if (name.Length is 0 or > 128 || category.Length is 0 or > 64)
                Review("Skipped: invalid name or category length");
            else if (protein is null || fat is null || carbs is null || kcal is null)
                Review("Skipped: missing required values (null)");
            else if (protein < 0 || fat < 0 || kcal < 0 || (strict && carbs < 0))
                Review("Skipped: negative value");
            else if (!seen.Add((name, category)))
                Review("Skipped: duplicate name and category in file");
            else
            {
                if (carbs < 0)
                {
                    Review("Eligible with carbohydrate adjusted to 0 g");
                    plan.Adjustments++;
                }
                plan.Rows.Add(new(id, name, category, protein.Value, fat.Value,
                    Math.Max(0m, carbs.Value), kcal.Value));
            }
        }
        return plan;
    }
}
