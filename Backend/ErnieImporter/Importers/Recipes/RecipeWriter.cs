using System.Text.Json;
using Npgsql;
using NpgsqlTypes;

namespace ErnieImporter.Importers.Recipes;

internal static class RecipeWriter
{
    public static async Task Run(NpgsqlConnection db, NpgsqlTransaction tx, Recipe[] recipes, int owner, bool apply)
    {
        var existing = new HashSet<string>(StringComparer.Ordinal);
        await using var find = new NpgsqlCommand(
            "SELECT name FROM public.recipes WHERE owner_id = $1 AND name = ANY($2)", db, tx);
        find.Parameters.AddWithValue(owner);
        find.Parameters.AddWithValue(recipes.Select(r => r.Name).ToArray());
        await using (var reader = await find.ExecuteReaderAsync())
            while (await reader.ReadAsync()) existing.Add(reader.GetString(0));

        var pending = recipes.Where(r => !existing.Contains(r.Name)).ToArray();
        Console.WriteLine($"New: {pending.Length}. Existing recipes skipped: {existing.Count}.");
        var required = pending.SelectMany(r => r.Ingredients)
            .Select(i => (i.Food, i.Category)).Distinct().ToArray();
        var ids = new Dictionary<(string Food, string Category), long>();
        const string lookup = """
            SELECT f.name, c.name, f.id
            FROM public.food f JOIN public.category c ON c.id = f.category_id
            WHERE f.name = ANY($1)
            """;
        await using var foods = new NpgsqlCommand(lookup, db, tx);
        foods.Parameters.AddWithValue(required.Select(i => i.Food).Distinct().ToArray());
        await using (var reader = await foods.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                var key = (reader.GetString(0), reader.GetString(1));
                if (!ids.TryAdd(key, reader.GetInt64(2))) ids[key] = 0; // ambiguous
            }
        }
        var errors = new List<string>();
        foreach (var key in required)
        {
            if (!ids.TryGetValue(key, out var id)) errors.Add($"Missing: {key.Food} / {key.Category}");
            else if (id == 0) errors.Add($"Multiple matches: {key.Food} / {key.Category}");
        }
        if (errors.Count > 0)
            throw new InvalidDataException("No recipes written. Check your food import.\n" + string.Join("\n", errors));

        if (!apply || pending.Length == 0) return;

        // PostgreSQL assigns the recipe IDs. RETURNING links each new row to its ordered items.
        var payload = pending.Select(r => new
        {
            name = r.Name,
            portions = r.Portions,
            instructions = string.Join("\n", r.Steps.Select((s, i) => $"{i + 1}. {s}")),
            items = r.Ingredients.Select((item, index) => new
            {
                food_id = ids[(item.Food, item.Category)],
                grams = item.Grams,
                position_in_recipe = index + 1
            })
        });
        const string sql = """
            WITH source_rows AS (
                SELECT * FROM jsonb_to_recordset($1::jsonb)
                    AS r(name text, portions int, instructions text, items jsonb)
            ), added AS (
                INSERT INTO public.recipes (name, number_portions, preparation_steps, owner_id, image_link)
                SELECT name, portions, instructions, $2, NULL FROM source_rows
                RETURNING id, name
            ), linked AS (
                INSERT INTO public.ingredients (recipe_id, food_id, quantity_g, ingredient_order)
                SELECT a.id, i.food_id, i.grams, i.position_in_recipe
                FROM added a JOIN source_rows s ON s.name = a.name
                CROSS JOIN LATERAL jsonb_to_recordset(s.items)
                    AS i(food_id bigint, grams numeric, position_in_recipe int)
                RETURNING recipe_id
            )
            SELECT (SELECT count(*) FROM added), (SELECT count(*) FROM linked)
            """;
        await using var insert = new NpgsqlCommand(sql, db, tx);
        insert.Parameters.AddWithValue(NpgsqlDbType.Jsonb, JsonSerializer.Serialize(payload));
        insert.Parameters.AddWithValue(owner);
        var expected = pending.Sum(r => r.Ingredients.Length);
        await using (var result = await insert.ExecuteReaderAsync())
        {
            if (!await result.ReadAsync() || result.GetInt64(0) != pending.Length || result.GetInt64(1) != expected)
                throw new InvalidDataException("Row counts did not match. Import cancelled.");
        }
        Console.WriteLine($"Inserted {pending.Length} recipes and {expected} ingredient rows.");
    }
}
