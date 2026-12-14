using ErnieImporter.Core;
using ErnieImporter.Importers;
using ErnieImporter.Importers.Foods;
using ErnieImporter.Importers.Recipes;
using ErnieImporter.Importers.Users;

// Order matters when importing all data in one transaction.
ImportCommand[] commands =
[
    new("foods", FoodImporter.Prepare, AllowStrict: true),
    new("recipes", RecipeImporter.Prepare, NeedsOwner: true),
    new("tags", TagImporter.Prepare, NeedsOwner: true),
    new("diets", DietImporter.Prepare),
    new("allergens", AllergenImporter.Prepare),
    new("users", UserImporter.Prepare, IncludeInAll: false)
];

return await ImportCli.RunAsync(args, commands);
