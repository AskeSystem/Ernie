using System.ComponentModel.DataAnnotations;
using System.Data;
using Backend.DTO;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [Route("api/recipes")]
    public sealed class RecipesController : CurrentUserController
    {
        private readonly ApplicationDbContext _db;

        public RecipesController(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        // GET: /api/recipes
        [HttpGet]
        public async Task<List<RecipeDto>> List([FromQuery] int? tagId, CancellationToken ct)
        {
            return await Read(MyRecipes, tagId, ct);
        }

        // GET: /api/recipes/{id}
        [HttpGet("{id:long}")]
        public async Task<ActionResult<RecipeDto>> Get(long id, CancellationToken ct)
        {
            var recipe = (await Read(MyRecipes.Where(r => r.Id == id), null, ct)).SingleOrDefault();
            if (recipe is null)
            {
                return NotFound();
            }

            return Ok(recipe);
        }

        // POST: /api/recipes
        [HttpPost]
        public async Task<ActionResult<RecipeDto>> Create(RecipeRequest request, CancellationToken ct)
        {
            if (request.Ingredients.Any(i => i is null || i.FoodId <= 0 || decimal.Round(i.QuantityG, 3) != i.QuantityG))
            {
                return BadRequest("Each ingredient needs a food ID and a quantity with up to three decimal places.");
            }

            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            if (!await OwnsTags(request.TagIds, ct))
            {
                return BadRequest("Unknown tag in this collection.");
            }

            var recipe = new Recipe
            {
                Name = request.Name.Trim(),
                PreparationSteps = request.PreparationSteps,
                OwnerId = CurrentUserId
            };
            _db.Recipes.Add(recipe);
            Apply(recipe, request, []);
            await _db.SaveChangesAsync(ct);
            var dto = (await Read(MyRecipes.Where(r => r.Id == recipe.Id), null, ct)).Single();
            await transaction.CommitAsync(ct);
            return CreatedAtAction(nameof(Get), new { recipe.Id }, dto);
        }

        // PUT: /api/recipes/{id}
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, RecipeRequest request, CancellationToken ct)
        {
            if (request.Ingredients.Any(i => i is null || i.FoodId <= 0 || decimal.Round(i.QuantityG, 3) != i.QuantityG))
            {
                return BadRequest("Each ingredient needs a food ID and a quantity with up to three decimal places.");
            }

            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var recipe = await MyRecipes.Include(r => r.Ingredients).SingleOrDefaultAsync(r => r.Id == id, ct);
            if (recipe is null)
            {
                return NotFound();
            }

            var tags = await _db.RecipeTags.Where(t => t.RecipeId == id).ToListAsync(ct);
            if (!await OwnsTags(request.TagIds, ct))
            {
                return BadRequest("Unknown tag in this collection.");
            }

            var removed = tags.Select(t => t.TagId).Except(request.TagIds).ToArray();
            Apply(recipe, request, tags);
            await _db.SaveChangesAsync(ct);
            await DeleteUnused(removed, ct);
            await transaction.CommitAsync(ct);
            return NoContent();
        }

        // DELETE: /api/recipes/{id}
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id, CancellationToken ct)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var recipe = await MyRecipes.SingleOrDefaultAsync(r => r.Id == id, ct);
            if (recipe is null)
            {
                return NotFound();
            }

            if (await _db.Servings.AnyAsync(m => m.RecipeId == id, ct))
            {
                return Conflict("A saved serving still references this recipe.");
            }

            var removed = await _db.RecipeTags.Where(t => t.RecipeId == id).Select(t => t.TagId).ToArrayAsync(ct);
            _db.Recipes.Remove(recipe);
            await _db.SaveChangesAsync(ct);
            await DeleteUnused(removed, ct);
            await tx.CommitAsync(ct);
            return NoContent();
        }

        private IQueryable<Recipe> MyRecipes
        {
            get
            {
                return _db.Recipes.Where(r => r.OwnerId == CurrentUserId);
            }
        }

        private IQueryable<Tag> VisibleTags
        {
            get
            {
                return _db.Tags.Where(t =>
                    _db.RecipeTags.Any(link => link.TagId == t.Id && link.Recipe.OwnerId == CurrentUserId));
            }
        }

        private async Task<bool> OwnsTags(List<int> ids, CancellationToken ct)
        {
            var requestedCount = ids.Distinct().Count();
            var ownedCount = await VisibleTags.CountAsync(tag => ids.Contains(tag.Id), ct);
            return ownedCount == requestedCount;
        }

        private async Task DeleteUnused(int[] ids, CancellationToken ct)
        {
            await _db.Tags.Where(t => ids.Contains(t.Id)
                && !_db.RecipeTags.Any(link => link.TagId == t.Id)).ExecuteDeleteAsync(ct);
        }

        private void Apply(Recipe recipe, RecipeRequest request, List<RecipeTag> tags)
        {
            recipe.Name = request.Name.Trim();
            recipe.ImageLink = request.ImageLink;
            recipe.PreparationSteps = request.PreparationSteps;
            recipe.NumberPortions = request.NumberPortions;

            // Reuse positions so swapping two foods keeps the unique (recipe, order) key valid.
            var previous = recipe.Ingredients.ToDictionary(i => i.IngredientOrder);
            for (var index = 0; index < request.Ingredients.Count; index++)
            {
                var order = index + 1;
                if (!previous.Remove(order, out var item))
                {
                    item = new Ingredient { IngredientOrder = order };
                    recipe.Ingredients.Add(item);
                }
                item.FoodId = request.Ingredients[index].FoodId;
                item.QuantityG = request.Ingredients[index].QuantityG;
            }

            _db.Ingredients.RemoveRange(previous.Values);
            ReplaceLinks(_db.RecipeTags, tags, request.TagIds, t => t.TagId,
                id => new RecipeTag { Recipe = recipe, TagId = id });
        }

        private async Task<List<RecipeDto>> Read(IQueryable<Recipe> query, int? tagId, CancellationToken ct)
        {
            if (tagId.HasValue)
            {
                query = query.Where(r => _db.RecipeTags.Any(t => t.RecipeId == r.Id && t.TagId == tagId));
            }

            var recipes = await query.AsNoTracking().OrderBy(r => r.Name).ThenBy(r => r.Id)
                .Include(r => r.Ingredients).ThenInclude(i => i.Food).ToListAsync(ct);
            if (recipes.Count == 0)
            {
                return [];
            }

            var recipeIds = recipes.Select(r => r.Id).ToArray();
            var foodIds = recipes.SelectMany(r => r.Ingredients).Select(i => i.FoodId).Distinct().ToArray();

            var tagRows = await _db.RecipeTags
                .Where(t => recipeIds.Contains(t.RecipeId))
                .OrderBy(t => t.TagId)
                .Select(t => new { t.RecipeId, t.TagId })
                .ToListAsync(ct);
            var tags = tagRows.ToLookup(t => t.RecipeId);

            var allergenRows = await _db.FoodAllergens
                .Where(a => foodIds.Contains(a.FoodId))
                .Select(a => new { a.FoodId, a.AllergenId })
                .ToListAsync(ct);
            var allergens = allergenRows.ToLookup(a => a.FoodId, a => a.AllergenId);

            var dietRows = await _db.FoodDiets
                .Where(d => foodIds.Contains(d.FoodId))
                .Select(d => new { d.FoodId, d.DietId })
                .ToListAsync(ct);
            var diets = dietRows.ToLookup(d => d.FoodId, d => d.DietId);

            var result = new List<RecipeDto>(recipes.Count);
            foreach (var recipe in recipes)
            {
                var foods = recipe.Ingredients.Select(i => i.FoodId).Distinct().ToList();
                var commonDiets = foods.Count == 0 ? new HashSet<int>() : diets[foods[0]].ToHashSet();
                foreach (var food in foods.Skip(1))
                {
                    commonDiets.IntersectWith(diets[food]);
                }

                var total = RecipeNutrition.Total(recipe);
                var perPortion = recipe.NumberPortions > 0 ? total.Divide(recipe.NumberPortions) : default;
                var ingredients = recipe.Ingredients.OrderBy(i => i.IngredientOrder)
                    .Select(i => new IngredientDto(i.FoodId, i.Food.Name, i.QuantityG))
                    .ToList();

                result.Add(new RecipeDto(
                    recipe.Id, recipe.Name, recipe.ImageLink, recipe.PreparationSteps, recipe.NumberPortions,
                    ingredients, tags[recipe.Id].Select(t => t.TagId).ToList(), total, perPortion,
                    foods.SelectMany(f => allergens[f]).Distinct().Order().ToList(),
                    commonDiets.Order().ToList()));
            }

            return result;
        }
    }

    public sealed record IngredientRequest(
        long FoodId, [Range(typeof(decimal), "0.001", "999999999.999")] decimal QuantityG);

    public sealed record RecipeRequest(
        [Required, MaxLength(128)] string Name,
        string? ImageLink,
        [Required] string PreparationSteps,
        [Range(1, int.MaxValue)] int NumberPortions,
        [Required, MinLength(1)] List<IngredientRequest> Ingredients,
        [Required] List<int> TagIds);

    public sealed record IngredientDto(long FoodId, string FoodName, decimal QuantityG);
    public sealed record RecipeDto(long Id, string Name, string? ImageLink, string PreparationSteps,
        int NumberPortions, List<IngredientDto> Ingredients, List<int> TagIds, Nutrients TotalNutrition, Nutrients PerPortionNutrition,
        List<int> AllergenIds, List<int> DietIds);

    public readonly record struct Nutrients(decimal CaloriesKcal, decimal ProteinsG, decimal FatsG, decimal CarbohydratesG)
    {
        public Nutrients Divide(decimal by)
        {
            return new(CaloriesKcal / by, ProteinsG / by, FatsG / by, CarbohydratesG / by);
        }

        public static Nutrients From(NutritionData n)
        {
            return new(n.CaloriesKcalPer100g, n.ProteinsGPer100g, n.FatsGPer100g, n.CarbohydratesGPer100g);
        }

        public static Nutrients operator *(Nutrients n, decimal scale)
        {
            return new(n.CaloriesKcal * scale, n.ProteinsG * scale, n.FatsG * scale, n.CarbohydratesG * scale);
        }
    }

    internal static class RecipeNutrition
    {
        internal static Nutrients Total(Recipe recipe)
        {
            var total = new NutritionData();
            foreach (var ingredient in recipe.Ingredients)
            {
                total += ingredient.Food.GetNutritionData().PerGrams(ingredient.QuantityG);
            }

            return Nutrients.From(total);
        }
    }
}
