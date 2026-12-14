using System.Text.Json;
using System.Text.Json.Serialization;
using Npgsql;

namespace ErnieImporter.Core;

internal enum LabelKind { Tag, Diet, Allergen }

internal static class LabelImport
{
    private sealed record Label(string Name, string[]? Recipes, FoodLink[]? Foods);
    private sealed record FoodLink(string Food, string Category, string? Presence);
    private sealed record Link(string Name, string Target, string Category, string? Presence);

    public static DatabaseWork Prepare(ImportOptions options, LabelKind kind)
    {
        var settings = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        };
        var labels = JsonSerializer.Deserialize<Label[]>(File.ReadAllText(options.Input), settings);
        if (labels is not { Length: > 0 }) throw new InvalidDataException("Empty label file.");
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var links = new List<Link>();
        foreach (var label in labels)
        {
            if (label is null || string.IsNullOrWhiteSpace(label.Name) || label.Name.Trim() != label.Name ||
                label.Name.Length > (kind == LabelKind.Tag ? 128 : 64) || !names.Add(label.Name))
                throw new InvalidDataException("Invalid or duplicate label name.");
            if (kind == LabelKind.Tag)
            {
                if (label.Foods != null) throw new InvalidDataException("Tags use recipes, not foods.");
                foreach (string recipe in label.Recipes ?? [])
                {
                    if (string.IsNullOrWhiteSpace(recipe)) throw new InvalidDataException("Missing recipe name.");
                    links.Add(new(label.Name, recipe, "", null));
                }
            }
            else
            {
                if (label.Recipes != null) throw new InvalidDataException("Diet and allergen links require foods.");
                foreach (var item in label.Foods ?? [])
                {
                    if (item is null || string.IsNullOrWhiteSpace(item.Food) || string.IsNullOrWhiteSpace(item.Category))
                        throw new InvalidDataException("A food link requires an exact food name and category.");
                    if (kind == LabelKind.Allergen && (string.IsNullOrWhiteSpace(item.Presence) || item.Presence.Length > 16))
                        throw new InvalidDataException("Supply an explicit presence value of 1–16 characters per allergen link.");
                    if (kind == LabelKind.Diet && item.Presence != null)
                        throw new InvalidDataException("Presence only applies to allergens.");
                    links.Add(new(label.Name, item.Food, item.Category, item.Presence));
                }
            }
        }
        if (links.DistinctBy(x => (x.Name, x.Target, x.Category)).Count() != links.Count)
            throw new InvalidDataException("Duplicate link in the input file.");
        Console.WriteLine($"{kind} names ({names.Count}): {string.Join(", ", names)}. Requested links: {links.Count}.");
        return (db, tx) => Run(db, tx, options, kind, names.ToArray(), links);
    }

    private static async Task Run(NpgsqlConnection db, NpgsqlTransaction tx, ImportOptions options,
        LabelKind kind, string[] names, List<Link> links)
    {
        // Only these hard-coded identifiers enter SQL. All input values are parameters.
        var (table, join, targetId, labelId) = kind switch
        {
            LabelKind.Tag => ("tags", "recipes_to_tags", "recipe_id", "tag_id"),
            LabelKind.Diet => ("diets", "food_to_diets", "food_id", "diet_id"),
            LabelKind.Allergen => ("allergens", "food_to_allergens", "food_id", "allergen_id"),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        var targets = new Dictionary<(string, string), long>();
        if (links.Count > 0)
        {
            string sql = kind == LabelKind.Tag
                ? "SELECT name, ''::text, id FROM public.recipes WHERE name = ANY($1) AND owner_id = $2"
                : "SELECT f.name, c.name, f.id FROM public.food f JOIN public.category c ON f.category_id = c.id WHERE f.name = ANY($1)";
            await using var find = new NpgsqlCommand(sql, db, tx);
            find.Parameters.AddWithValue(links.Select(l => l.Target).Distinct().ToArray());
            if (kind == LabelKind.Tag) find.Parameters.AddWithValue(options.Owner);
            await using var reader = await find.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var key = (reader.GetString(0), reader.GetString(1));
                if (!targets.TryAdd(key, reader.GetInt64(2))) targets[key] = 0;
            }
        }
        foreach (var l in links)
            if (!targets.TryGetValue((l.Target, l.Category), out var id) || id == 0)
                throw new InvalidDataException($"Missing or ambiguous target: {l.Target} {l.Category}");

        string nameQuery = $"""
            SELECT item FROM unnest($1::text[]) AS names(item)
            WHERE NOT EXISTS (SELECT 1 FROM public.{table} t WHERE t.name = item)
            """;
        var sqlNames = options.Apply
            ? $"INSERT INTO public.{table} (name) {nameQuery} ORDER BY item ON CONFLICT (name) DO NOTHING"
            : $"SELECT count(*) FROM ({nameQuery}) pending";
        await using var addNames = new NpgsqlCommand(sqlNames, db, tx);
        addNames.Parameters.AddWithValue(names);
        long newNames = options.Apply ? await addNames.ExecuteNonQueryAsync() : (long)(await addNames.ExecuteScalarAsync())!;
        Console.WriteLine($"New names: {newNames}.");
        if (links.Count == 0) return;

        var payload = JsonSerializer.Serialize(links.Select(l => new
        {
            name = l.Name, target = targets[(l.Target, l.Category)], presence = l.Presence
        }));
        string input = "jsonb_to_recordset($1::jsonb) AS x(name text, target bigint, presence text)";
        string extraColumn = kind == LabelKind.Allergen ? ", presence" : "";
        string extraValue = kind == LabelKind.Allergen ? ", x.presence" : "";
        var sqlLinks = options.Apply
            ? $"""
                INSERT INTO public.{join} ({targetId}, {labelId}{extraColumn})
                SELECT x.target, t.id{extraValue} FROM {input}
                JOIN public.{table} t ON t.name = x.name
                ON CONFLICT ({targetId}, {labelId}) DO NOTHING
                """
            : $"""
                SELECT count(*) FROM {input}
                LEFT JOIN public.{table} t ON t.name = x.name
                WHERE NOT EXISTS (
                    SELECT 1 FROM public.{join} j WHERE j.{targetId} = x.target AND j.{labelId} = t.id
                )
                """;
        await using var addLinks = new NpgsqlCommand(sqlLinks, db, tx);
        addLinks.Parameters.AddWithValue(NpgsqlTypes.NpgsqlDbType.Jsonb, payload);
        long newLinks = options.Apply ? await addLinks.ExecuteNonQueryAsync() : (long)(await addLinks.ExecuteScalarAsync())!;
        Console.WriteLine($"New links: {newLinks}. Existing links kept: {links.Count - newLinks}.");
    }
}
