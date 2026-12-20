using System.Text.Json;
using Npgsql;
using NpgsqlTypes;

namespace ErnieImporter.Importers.Foods;

internal static class FoodWriter
{
    public static async Task Run(NpgsqlConnection db, NpgsqlTransaction transaction, List<FoodRow> rows, bool apply)
    {
        var payload = JsonSerializer.Serialize(rows, JsonSerializerOptions.Web);
        if (!apply)
        {
            const string check = """
                WITH incoming AS (
                    SELECT * FROM jsonb_to_recordset($1::jsonb) AS r(name text, category text)
                )
                SELECT count(DISTINCT r.category) FILTER (WHERE c.id IS NULL),
                       count(*) FILTER (WHERE NOT EXISTS (
                           SELECT 1 FROM public.food f WHERE f.name = r.name AND f.category_id = c.id
                       ))
                FROM incoming r LEFT JOIN public.category c ON c.name = r.category
                """;
            await using var query = new NpgsqlCommand(check, db, transaction);
            query.Parameters.AddWithValue(NpgsqlDbType.Jsonb, payload);
            await using var reader = await query.ExecuteReaderAsync();
            await reader.ReadAsync();
            Console.WriteLine($"New categories: {reader.GetInt64(0)}. New foods: {reader.GetInt64(1)}.");
            return;
        }

        const string addCategories = """
            INSERT INTO public.category (name)
            SELECT item FROM unnest($1::text[]) AS names(item)
            WHERE NOT EXISTS (SELECT 1 FROM public.category c WHERE c.name = item)
            ORDER BY item
            ON CONFLICT (name) DO NOTHING
            """;
        await using var categories = new NpgsqlCommand(addCategories, db, transaction);
        categories.Parameters.AddWithValue(NpgsqlDbType.Array | NpgsqlDbType.Text,
            rows.Select(r => r.Category).Distinct().ToArray());
        var categoryCount = await categories.ExecuteNonQueryAsync();

        // Values are parameters. PostgreSQL handles identity columns and numeric scale.
        const string addFoods = """
            INSERT INTO public.food
                (name, image_link, category_id, proteins_g_per_100g,
                 fats_g_per_100g, carbohydrates_g_per_100g, calories_kcal_per_100g)
            SELECT r.name, NULL, c.id, r.protein, r.fat, r.carbs, r.kcal
            FROM jsonb_to_recordset($1::jsonb) AS r(
                name text, category text, protein numeric, fat numeric, carbs numeric, kcal numeric)
            JOIN public.category c ON c.name = r.category
            WHERE NOT EXISTS (
                SELECT 1 FROM public.food f
                WHERE f.category_id = c.id AND f.name = r.name
            )
            """;
        await using var foods = new NpgsqlCommand(addFoods, db, transaction);
        foods.Parameters.AddWithValue(NpgsqlDbType.Jsonb, payload);
        var foodCount = await foods.ExecuteNonQueryAsync();

        Console.WriteLine($"New categories: {categoryCount}. New foods: {foodCount}. Existing: {rows.Count - foodCount}.");
    }
}
