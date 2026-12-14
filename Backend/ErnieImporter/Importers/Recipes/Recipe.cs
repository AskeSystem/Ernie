using System.Text.Json;

namespace ErnieImporter.Importers.Recipes;

internal record Ingredient(string Food, string Category, int FdcId, decimal Grams);

internal record Recipe(string Name, int Portions, Ingredient[] Ingredients, string[] Steps)
{
    public static Recipe[] Load(string path)
    {
        var recipes = JsonSerializer.Deserialize<Recipe[]>(File.ReadAllText(path), JsonSerializerOptions.Web);
        if (recipes is not { Length: > 0 }) throw new InvalidDataException("Empty recipe collection.");
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var recipe in recipes)
        {
            if (recipe is null || string.IsNullOrWhiteSpace(recipe.Name) || recipe.Name.Length > 128 ||
                recipe.Name != recipe.Name.Trim() || !names.Add(recipe.Name))
                throw new InvalidDataException("Missing, duplicate or invalid recipe name.");
            if (recipe.Portions <= 0 || recipe.Steps is not { Length: > 0 } ||
                recipe.Steps.Any(string.IsNullOrWhiteSpace) || recipe.Ingredients is not { Length: > 0 })
                throw new InvalidDataException($"Check portions, ingredients and steps for {recipe.Name}.");
            foreach (var item in recipe.Ingredients)
                if (item is null || string.IsNullOrWhiteSpace(item.Food) || string.IsNullOrWhiteSpace(item.Category)
                    || item.Grams is <= 0 or >= 1000000000 || decimal.Round(item.Grams, 3) != item.Grams)
                    throw new InvalidDataException($"Invalid ingredient or quantity in {recipe.Name}.");
        }
        return recipes;
    }
}
