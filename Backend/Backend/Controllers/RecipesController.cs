using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text.Json;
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
        private readonly bool _hasDescription;
        private readonly bool _hasPreparationTime;

        public RecipesController(ApplicationDbContext db) : base(db)
        {
            _db = db;
            _hasDescription = RecipeFields.IsMapped<string>(db, RecipeFields.Description);
            _hasPreparationTime = RecipeFields.IsMapped<int?>(db, RecipeFields.PreparationTime);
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
            if (HasUnsupportedDetails(request))
            {
                return DetailsUnavailable();
            }

            var recipe = new Recipe
            {
                Name = request.Name.Trim(),
                PreparationSteps = request.Instructions,
                OwnerId = CurrentUserId
            };
            _db.Recipes.Add(recipe);
            var tagError = await ApplyTags(recipe, [], request.Tags, ct);
            if (tagError is not null)
            {
                return BadRequest(tagError);
            }

            Apply(recipe, request);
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

            if (HasUnsupportedDetails(request))
            {
                return DetailsUnavailable();
            }

            var tags = await _db.RecipeTags.Where(t => t.RecipeId == id).ToListAsync(ct);
            var tagError = await ApplyTags(recipe, tags, request.Tags, ct);
            if (tagError is not null)
            {
                return BadRequest(tagError);
            }

            var removed = tags.Where(link => _db.Entry(link).State == EntityState.Deleted)
                .Select(link => link.TagId).ToArray();
            Apply(recipe, request);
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

            var links = await _db.RecipeTags.Where(t => t.RecipeId == id).ToListAsync(ct);
            var removed = links.Select(t => t.TagId).ToArray();
            if (await _db.Servings.AnyAsync(s => s.RecipeId == id, ct))
            {
                if (!RecipeFields.IsMapped<DateTime?>(_db, RecipeFields.ArchivedAt))
                {
                    return Conflict("A saved serving still references this recipe. This backend has no archive field.");
                }

                _db.Entry(recipe).Property<DateTime?>(RecipeFields.ArchivedAt).CurrentValue = DateTime.UtcNow;
                _db.RecipeTags.RemoveRange(links);
            }
            else
            {
                _db.Recipes.Remove(recipe);
            }

            await _db.SaveChangesAsync(ct);
            await DeleteUnused(removed, ct);
            await tx.CommitAsync(ct);
            return NoContent();
        }

        private IQueryable<Recipe> MyRecipes
        {
            get
            {
                return RecipeFields.ActiveRecipes(_db).Where(r => r.OwnerId == CurrentUserId);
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

        // A JSON number reuses one of the caller's tag IDs. A string reuses or creates a tag by name.
        private async Task<string?> ApplyTags(Recipe recipe, List<RecipeTag> current, List<JsonElement> tags, CancellationToken ct)
        {
            var ids = new HashSet<int>();
            var names = new List<string>();
            foreach (var tag in tags)
            {
                if (tag.ValueKind == JsonValueKind.Number && tag.TryGetInt32(out var id) && id > 0)
                {
                    ids.Add(id);
                }
                else if (tag.ValueKind == JsonValueKind.String)
                {
                    var name = tag.GetString()!.Trim();
                    if (name.Length is 0 or > 128 || name.Contains('\0'))
                    {
                        return "Tag names must contain 1 to 128 characters.";
                    }
                    names.Add(name);
                }
                else
                {
                    return "Each tag must be a name or a positive tag ID.";
                }
            }

            var requestedIds = ids.ToArray();
            if (requestedIds.Length > 0)
            {
                var ownedCount = await VisibleTags.CountAsync(t => requestedIds.Contains(t.Id), ct);
                if (ownedCount != requestedIds.Length)
                {
                    return "Unknown tag in this collection.";
                }
            }

            if (names.Count > 0)
            {
                var matches = await TagNames.DistinctInputs(_db, names.ToArray())
                    .Select(name => new
                    {
                        Name = name,
                        TagId = _db.Tags.Where(t => t.Name.ToLower() == name.ToLower())
                            .OrderByDescending(t => requestedIds.Contains(t.Id))
                            .ThenByDescending(t => _db.RecipeTags.Any(link =>
                                link.TagId == t.Id && link.Recipe.OwnerId == CurrentUserId))
                            .ThenBy(t => t.Id)
                            .Select(t => (int?)t.Id)
                            .FirstOrDefault()
                    })
                    .ToListAsync(ct);

                foreach (var match in matches)
                {
                    if (match.TagId.HasValue)
                    {
                        ids.Add(match.TagId.Value);
                    }
                    else
                    {
                        _db.RecipeTags.Add(new RecipeTag { Recipe = recipe, Tag = new Tag { Name = match.Name } });
                    }
                }
            }

            ReplaceLinks(_db.RecipeTags, current, ids, link => link.TagId,
                id => new RecipeTag { Recipe = recipe, TagId = id });
            return null;
        }

        private async Task DeleteUnused(int[] ids, CancellationToken ct)
        {
            if (ids.Length == 0)
            {
                return;
            }

            await _db.Tags.Where(t => ids.Contains(t.Id)
                && !_db.RecipeTags.Any(link => link.TagId == t.Id)).ExecuteDeleteAsync(ct);
        }

        private bool HasUnsupportedDetails(RecipeRequest request)
        {
            return (!_hasDescription && request.Description is not null) ||
                   (!_hasPreparationTime && request.PreparationTime.HasValue);
        }

        private ObjectResult DetailsUnavailable()
        {
            return Problem(statusCode: StatusCodes.Status501NotImplemented,
                title: "Storage for the supplied recipe details is not available.");
        }

        private void Apply(Recipe recipe, RecipeRequest request)
        {
            recipe.Name = request.Name.Trim();
            recipe.ImageLink = request.ImageUrl;
            if (_hasDescription)
            {
                _db.Entry(recipe).Property<string?>(RecipeFields.Description).CurrentValue = request.Description;
            }
            if (_hasPreparationTime)
            {
                _db.Entry(recipe).Property<int?>(RecipeFields.PreparationTime).CurrentValue = request.PreparationTime;
            }
            recipe.PreparationSteps = request.Instructions;
            recipe.NumberPortions = request.Servings;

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
        }

        private async Task<List<RecipeDto>> Read(IQueryable<Recipe> query, int? tagId, CancellationToken ct)
        {
            if (tagId.HasValue)
            {
                query = query.Where(r => _db.RecipeTags.Any(t => t.RecipeId == r.Id && t.TagId == tagId));
            }

            // Tracking retains mapped shadow-property values when the project provides those fields.
            query = _hasDescription || _hasPreparationTime ? query.AsTracking() : query.AsNoTracking();
            var recipes = await query.OrderBy(r => r.Name).ThenBy(r => r.Id)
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
                    commonDiets.Order().ToList(),
                    _hasDescription ? _db.Entry(recipe).Property<string?>(RecipeFields.Description).CurrentValue : null,
                    _hasPreparationTime ? _db.Entry(recipe).Property<int?>(RecipeFields.PreparationTime).CurrentValue : null));
            }

            return result;
        }
    }

    public sealed record IngredientRequest(
        long FoodId, [Range(typeof(decimal), "0.001", "999999999.999", ParseLimitsInInvariantCulture = true)] decimal QuantityG);

    public sealed record RecipeRequest(
        [Required, MaxLength(128)] string Name,
        string? ImageUrl,
        [Required] string Instructions,
        [Range(1, int.MaxValue)] int Servings,
        [Required, MinLength(1)] List<IngredientRequest> Ingredients,
        [Required] List<JsonElement> Tags,
        string? Description = null,
        [Range(0, int.MaxValue)] int? PreparationTime = null);

    public sealed record IngredientDto(long FoodId, string FoodName, decimal QuantityG);
    public sealed record RecipeDto(long Id, string Name, string? ImageUrl, string Instructions,
        int Servings, List<IngredientDto> Ingredients, List<int> Tags, Nutrients TotalNutrition, Nutrients PerPortionNutrition,
        List<int> AllergenIds, List<int> DietaryLabels, string? Description, int? PreparationTime);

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

    // Supported for either CLR or shadow properties without changing the project's EF model here.
    internal static class RecipeFields
    {
        public const string Description = "Description";
        public const string PreparationTime = "PreparationTime";
        public const string ArchivedAt = "ArchivedAt";

        public static bool IsMapped<T>(ApplicationDbContext db, string name)
        {
            return db.Model.FindEntityType(typeof(Recipe))?.FindProperty(name)?.ClrType == typeof(T);
        }

        public static IQueryable<Recipe> ActiveRecipes(ApplicationDbContext db)
        {
            if (IsMapped<DateTime?>(db, ArchivedAt))
            {
                return db.Recipes.Where(r => EF.Property<DateTime?>(r, ArchivedAt) == null);
            }
            return db.Recipes;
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
