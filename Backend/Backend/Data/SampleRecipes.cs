using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

internal static class SampleRecipes
{
    // The dedicated recipe owner from ErnieImporter's seed. Never copy other administrators' collections.
    private const string OwnerLogin = "admin@ernierecipe.com";

    internal static async Task CopyAsync(ApplicationDbContext db, int userId, CancellationToken ct)
    {
        var samples = await db.Recipes.AsNoTracking().AsSingleQuery()
            .Where(r => r.Owner.Login.ToLower() == OwnerLogin &&
                (r.Owner.Role.ToLower() == "admin" || r.Owner.Role.ToLower() == "administrator") &&
                r.NumberPortions > 0 && r.Ingredients.Any())
            .OrderBy(r => r.Id)
            .Select(r => new
            {
                r.Name, r.ImageLink, r.PreparationSteps, r.NumberPortions, r.Ingredients,
                Tags = db.RecipeTags.Where(t => t.RecipeId == r.Id).Select(t => t.TagId).ToList()
            }).ToListAsync(ct);

        foreach (var sample in samples)
        {
            var copy = new Recipe
            {
                OwnerId = userId,
                Name = sample.Name,
                ImageLink = sample.ImageLink,
                PreparationSteps = sample.PreparationSteps,
                NumberPortions = sample.NumberPortions
            };
            foreach (var item in sample.Ingredients)
            {
                copy.Ingredients.Add(new Ingredient
                {
                    FoodId = item.FoodId,
                    QuantityG = item.QuantityG,
                    IngredientOrder = item.IngredientOrder
                });
            }

            // Share the food and tag IDs, but give each recipe its own links.
            db.Recipes.Add(copy);
            foreach (var tagId in sample.Tags)
                db.RecipeTags.Add(new RecipeTag { Recipe = copy, TagId = tagId });
        }

        await db.SaveChangesAsync(ct);
    }
}
