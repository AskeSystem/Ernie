using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq.Expressions;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [Route("api/servings")]
    public sealed class ServingsController : CurrentUserController
    {
        private readonly ApplicationDbContext _db;

        public ServingsController(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        private IQueryable<Serving> MyServings
        {
            get
            {
                return _db.Servings.Where(s => s.UserId == CurrentUserId);
            }
        }

        private static readonly Expression<Func<Serving, ServingDto>> ToDto = s => new ServingDto(
            s.Id, s.RecipeId, s.ServingTime, s.ServingOrder, s.PortionsConsumed, s.ServingCaloriesKcal,
            s.ServingProteinsG, s.ServingFatsG, s.ServingCarbohydratesG);

        // GET: /api/servings
        [HttpGet]
        public async Task<List<ServingDto>> List([FromQuery] DateTimeOffset? from, [FromQuery] DateTimeOffset? until, CancellationToken ct)
        {
            var query = MyServings;
            if (from.HasValue)
            {
                query = query.Where(s => s.ServingTime >= from.Value.UtcDateTime);
            }

            if (until.HasValue)
            {
                query = query.Where(s => s.ServingTime < until.Value.UtcDateTime);
            }

            return await query.OrderBy(s => s.ServingTime).ThenBy(s => s.ServingOrder).ThenBy(s => s.Id)
                .Select(ToDto).ToListAsync(ct);
        }

        // GET: /api/servings/{id}
        [HttpGet("{id:long}")]
        public async Task<ActionResult<ServingDto>> Get(long id, CancellationToken ct)
        {
            var serving = await MyServings.Where(s => s.Id == id).Select(ToDto).SingleOrDefaultAsync(ct);
            if (serving is null)
            {
                return NotFound();
            }

            return Ok(serving);
        }

        // POST: /api/servings
        [HttpPost]
        public async Task<ActionResult<ServingDto>> Create(ServingRequest request, CancellationToken ct)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
            var serving = new Serving { UserId = CurrentUserId, ServingTime = DateTime.UtcNow };
            var error = await Apply(serving, request, ct);
            if (error is not null)
            {
                return error;
            }

            _db.Servings.Add(serving);
            await _db.SaveChangesAsync(ct);
            var dto = await MyServings.Where(s => s.Id == serving.Id).Select(ToDto).SingleAsync(ct);
            await transaction.CommitAsync(ct);
            return CreatedAtAction(nameof(Get), new { serving.Id }, dto);
        }

        // PUT: /api/servings/{id}
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, ServingRequest request, CancellationToken ct)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
            var serving = await MyServings.SingleOrDefaultAsync(s => s.Id == id, ct);
            if (serving is null)
            {
                return NotFound();
            }

            var previousRecipeId = serving.RecipeId;
            var error = await Apply(serving, request, ct);
            if (error is not null)
            {
                return error;
            }

            await _db.SaveChangesAsync(ct);
            if (previousRecipeId != serving.RecipeId)
                await RemoveUnusedRecipe(previousRecipeId, ct);
            await transaction.CommitAsync(ct);
            return NoContent();
        }

        // DELETE: /api/servings/{id}
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id, CancellationToken ct)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync(ct);
            var serving = await MyServings.SingleOrDefaultAsync(s => s.Id == id, ct);
            if (serving is null)
            {
                return NotFound();
            }

            _db.Servings.Remove(serving);
            await _db.SaveChangesAsync(ct);
            await RemoveUnusedRecipe(serving.RecipeId, ct);
            await transaction.CommitAsync(ct);
            return NoContent();
        }

        // A deleted recipe only needs a row while a saved serving still references its ID.
        private Task RemoveUnusedRecipe(long recipeId, CancellationToken ct) =>
            _db.Recipes.Where(r => r.Id == recipeId && r.OwnerId == CurrentUserId &&
                !r.Ingredients.Any() && !_db.Servings.Any(s => s.RecipeId == r.Id))
                .ExecuteDeleteAsync(ct);

        private async Task<ActionResult?> Apply(Serving serving, ServingRequest request, CancellationToken ct)
        {
            if (decimal.Round(request.PortionsConsumed, 3) != request.PortionsConsumed)
            {
                return BadRequest("Portions can have at most three decimal places.");
            }

            if (request.ServingTime.HasValue)
            {
                serving.ServingTime = request.ServingTime.Value.UtcDateTime;
            }
            serving.ServingOrder = request.ServingOrder;

            // Keep the recorded nutrition when only the time or order changes.
            if (serving.Id != 0 && serving.RecipeId == request.RecipeId && serving.PortionsConsumed == request.PortionsConsumed)
            {
                return null;
            }

            var recipe = await RecipeFields.ActiveRecipes(_db).AsNoTracking().Include(r => r.Ingredients).ThenInclude(i => i.Food)
                .SingleOrDefaultAsync(r => r.OwnerId == CurrentUserId && r.Id == request.RecipeId, ct);
            if (recipe is null)
            {
                return NotFound("Recipe not found.");
            }

            if (recipe.NumberPortions <= 0 || recipe.Ingredients.Count == 0)
            {
                return BadRequest("The recipe needs ingredients and a positive portion count.");
            }

            var totals = RecipeNutrition.Total(recipe) * (request.PortionsConsumed / recipe.NumberPortions);
            serving.RecipeId = recipe.Id;
            serving.PortionsConsumed = request.PortionsConsumed;
            serving.ServingCaloriesKcal = totals.CaloriesKcal;
            serving.ServingProteinsG = totals.ProteinsG;
            serving.ServingFatsG = totals.FatsG;
            serving.ServingCarbohydratesG = totals.CarbohydratesG;
            return null;
        }
    }

    public sealed record ServingRequest(
        long RecipeId,
        [Range(typeof(decimal), "0.001", "9999999.999", ParseLimitsInInvariantCulture = true)] decimal PortionsConsumed,
        DateTimeOffset? ServingTime = null,
        [Range(1, short.MaxValue)] short ServingOrder = 1);

    public sealed record ServingDto(long Id, long RecipeId, DateTime ServingTime, short ServingOrder,
        decimal PortionsConsumed, decimal ServingCaloriesKcal, decimal ServingProteinsG,
        decimal ServingFatsG, decimal ServingCarbohydratesG);
}
