using System.Text.Json;
using ErnieImporter.Core;

namespace ErnieImporter.Importers.Foods;

internal static class FoodImporter
{
    public static DatabaseWork Prepare(ImportOptions options)
    {
        var plan = FoodReader.Read(options.Input, options.Strict);
        var review = Path.GetFullPath("review.json");
        if (string.Equals(review, options.Input, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Use a different input filename from review.json.");
        File.WriteAllText(review, JsonSerializer.Serialize(plan.Review, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Read {plan.Total}. Ready: {plan.Rows.Count} foods in {plan.Rows.Select(r => r.Category).Distinct().Count()} categories.");
        Console.WriteLine($"Skipped: {plan.Total - plan.Rows.Count}. Negative carbs adjusted: {plan.Adjustments}. Report: {review}");
        if (plan.Rows.Count == 0) throw new InvalidDataException("No eligible foods.");
        return (db, tx) => FoodWriter.Run(db, tx, plan.Rows, options.Apply);
    }
}
