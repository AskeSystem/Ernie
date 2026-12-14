using System.Text.Json;
using System.Text.Json.Serialization;

namespace ErnieImporter.Importers.Users;

internal sealed record NutritionProfile(
    decimal? DailyCaloriesTarget = null,
    decimal? DailyProteinsTargetG = null,
    decimal? DailyFatsTargetG = null,
    decimal? DailyCarbohydratesTargetG = null,
    int? MealsPerDay = null);

internal sealed record AvoidedFood(string Food, string Category);
internal sealed record UserRow(
    string Login, Guid SupabaseUserId, NutritionProfile? NutritionProfile = null,
    string[]? Allergens = null, string[]? Diets = null, AvoidedFood[]? AvoidedFoods = null,
    [property: JsonConverter(typeof(RoleConverter))] string? Role = null);

// PostgreSQL determines the role type. Keep string labels case-sensitive.
internal sealed class RoleConverter : JsonConverter<string>
{
    public override string Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options) =>
        reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString()!,
            JsonTokenType.Number when reader.TryGetInt64(out long id) =>
                id.ToString(System.Globalization.CultureInfo.InvariantCulture),
            _ => throw new JsonException("role must be a string or integer.")
        };

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value);
}

internal static class UserFile
{
    internal static readonly Guid ExampleId = Guid.Parse("11111111-1111-4111-8111-111111111111");

    public static UserRow[] Read(string path)
    {
        using var stream = File.OpenRead(path);
        using var document = JsonDocument.Parse(stream, new JsonDocumentOptions { AllowDuplicateProperties = false });
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            AllowDuplicateProperties = false
        };
        var root = document.RootElement;
        UserRow[]? users = root.ValueKind == JsonValueKind.Object
            ? [root.Deserialize<UserRow>(options)!]
            : root.Deserialize<UserRow[]>(options);
        if (users is not { Length: > 0 }) throw new InvalidDataException("Expected a user object or nonempty array.");
        var ids = new HashSet<Guid>();
        var logins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < users.Length; i++)
        {
            var row = users[i];
            void Fail(string message) => throw new InvalidDataException($"User {i+1}: {message}");
            if (row is null) throw new InvalidDataException($"User {i+1}: null record.");
            if (!ValidName(row.Login, 128) || !logins.Add(row.Login)) Fail("Invalid or duplicate login.");
            if (row.SupabaseUserId == Guid.Empty || !ids.Add(row.SupabaseUserId))
                Fail("Supply a unique, nonzero supabaseUserId.");
            if (row.Role is { } role && !ValidName(role, int.MaxValue))
                Fail("role cannot be empty or have surrounding whitespace.");
            if (row.NutritionProfile is { } profile)
            {
                decimal?[] values = [profile.DailyCaloriesTarget, profile.DailyProteinsTargetG,
                    profile.DailyFatsTargetG, profile.DailyCarbohydratesTargetG];
                if (values.All(v => v is null) && profile.MealsPerDay is null)
                    Fail("Supply a nutrition value or omit nutritionProfile.");
                if (values.Any(v => v is decimal n && (n < 0 || n >= 100000000 || decimal.Round(n, 2) != n)))
                    Fail("Nutrition values must fit numeric(10,2) and be nonnegative.");
                if (profile.MealsPerDay is < 0) Fail("mealsPerDay must be nonnegative.");
            }
            foreach (var labels in new[] { row.Allergens, row.Diets })
            {
                if (labels == null) continue;
                if (labels.Any(x => !ValidName(x, 64)) ||
                    labels.Distinct(StringComparer.OrdinalIgnoreCase).Count() != labels.Length)
                    Fail("Invalid or duplicate allergen or diet name.");
            }
            if (row.AvoidedFoods is { } foods &&
                (foods.Any(f => f is null || !ValidName(f.Food, 128) || !ValidName(f.Category, 64)) ||
                 foods.Distinct().Count() != foods.Length))
                Fail("Avoided foods require unique food and category pairs.");
        }
        return users;
    }

    private static bool ValidName(string? value, int limit) =>
        !string.IsNullOrWhiteSpace(value) && value.Length <= limit && value.Trim() == value && !value.Contains('\0');
}
