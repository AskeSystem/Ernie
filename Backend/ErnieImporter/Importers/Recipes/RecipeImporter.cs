using ErnieImporter.Core;

namespace ErnieImporter.Importers.Recipes;

internal static class RecipeImporter
{
    public static DatabaseWork Prepare(ImportOptions options)
    {
        var recipes = Recipe.Load(options.Input);
        Console.WriteLine($"{recipes.Length} recipes / {recipes.Sum(r => r.Ingredients.Length)} ingredient rows / " +
            $"{recipes.SelectMany(r => r.Ingredients).Select(i => (i.Food, i.Category)).Distinct().Count()} distinct foods");
        foreach (var r in recipes)
            Console.WriteLine($"{r.Name} ({r.Portions} portions, {r.Ingredients.Length} ingredients)");
        return (db, tx) => RecipeWriter.Run(db, tx, recipes, options.Owner, options.Apply);
    }
}
