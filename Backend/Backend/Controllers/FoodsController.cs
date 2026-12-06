using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text.Json.Serialization;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [Route("api/foods")]
    public sealed class FoodsController : ApiControllerBase
    {
        private readonly ApplicationDbContext _db;

        public FoodsController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /api/foods
        [HttpGet]
        public async Task<List<FoodDto>> List(
            [FromQuery] short? categoryId,
            [FromQuery] string? name,
            [FromQuery] int? dietId,
            CancellationToken ct,
            [FromQuery, Range(0, int.MaxValue)] int offset = 0,
            [FromQuery, Range(1, 200)] int limit = 50)
        {
            var query = _db.Foods.AsNoTracking();
            if (dietId.HasValue)
            {
                query = query.Where(f => _db.FoodDiets.Any(d => d.FoodId == f.Id && d.DietId == dietId));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(f => f.CategoryId == categoryId);
            }

            if (!string.IsNullOrWhiteSpace(name))
            {
                var term = name.Trim().ToLowerInvariant();
                query = query.Where(f => f.Name.ToLower().Contains(term));
            }

            var page = query.OrderBy(food => food.Name)
                .ThenBy(food => food.Id)
                .Skip(offset)
                .Take(limit);

            return await ReadFoods(page).ToListAsync(ct);
        }

        // GET: /api/foods/{id}
        [HttpGet("{id:long}")]
        public async Task<ActionResult<FoodDto>> Get(long id, CancellationToken ct)
        {
            var item = await ReadFoods(_db.Foods.Where(f => f.Id == id)).SingleOrDefaultAsync(ct);
            if (item is null)
            {
                return NotFound();
            }

            return Ok(item);
        }

        // POST: /api/foods
        [Authorize(Roles = CatalogRoles)]
        [HttpPost]
        public async Task<ActionResult<FoodDto>> Create(FoodRequest request, CancellationToken ct)
        {
            var food = new Food { Name = request.Name.Trim() };
            _db.Foods.Add(food);
            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var error = await Apply(food, request, ct);
            if (error is not null)
            {
                return BadRequest(error);
            }

            await _db.SaveChangesAsync(ct);
            var dto = await ReadFoods(_db.Foods.Where(f => f.Id == food.Id)).SingleAsync(ct);
            await transaction.CommitAsync(ct);
            return CreatedAtAction(nameof(Get), new { food.Id }, dto);
        }

        // PUT: /api/foods/{id}
        [Authorize(Roles = CatalogRoles)]
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, FoodRequest request, CancellationToken ct)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var food = await _db.Foods.FindAsync([id], ct);
            if (food is null)
            {
                return NotFound();
            }

            var error = await Apply(food, request, ct);
            if (error is not null)
            {
                return BadRequest(error);
            }

            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return NoContent();
        }

        // DELETE: /api/foods/{id}
        [Authorize(Roles = CatalogRoles)]
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id, CancellationToken ct)
        {
            var food = await _db.Foods.FindAsync([id], ct);
            if (food is null)
            {
                return NotFound();
            }

            if (await _db.Ingredients.AnyAsync(i => i.FoodId == id, ct))
            {
                return Conflict("A recipe still uses this food.");
            }

            _db.Foods.Remove(food);
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        private IQueryable<FoodDto> ReadFoods(IQueryable<Food> foods)
        {
            return foods.AsSplitQuery().Select(food => new FoodDto(
                food.Id,
                food.Name,
                food.ImageLink,
                food.CategoryId,
                food.ProteinsGPer100g,
                food.FatsGPer100g,
                food.CarbohydratesGPer100g,
                food.CaloriesKcalPer100g,
                _db.FoodAllergens
                    .Where(link => link.FoodId == food.Id)
                    .OrderBy(link => link.AllergenId)
                    .Select(link => new FoodAllergenDto(link.AllergenId, link.Presence))
                    .ToList(),
                _db.FoodDiets
                    .Where(link => link.FoodId == food.Id)
                    .OrderBy(link => link.DietId)
                    .Select(link => link.DietId)
                    .ToList()));
        }

        private async Task<string?> Apply(Food food, FoodRequest request, CancellationToken ct)
        {
            if (request.Allergens.Any(a => a is null) ||
                request.Allergens.DistinctBy(a => a.AllergenId).Count() != request.Allergens.Count)
            {
                return "Each allergen must appear once and have a presence.";
            }

            if (request.Allergens.Any(a => a.Presence is not ("contains" or "may_contain")))
            {
                return "Presence must be contains or may_contain.";
            }

            food.Name = request.Name.Trim();
            food.ImageLink = request.ImageLink;
            food.CategoryId = request.CategoryId;
            food.ProteinsGPer100g = request.ProteinsGPer100g;
            food.FatsGPer100g = request.FatsGPer100g;
            food.CarbohydratesGPer100g = request.CarbohydratesGPer100g;
            food.CaloriesKcalPer100g = request.CaloriesKcalPer100g;

            List<FoodAllergen> allergens = food.Id == 0 ? [] :
                await _db.FoodAllergens.Where(a => a.FoodId == food.Id).ToListAsync(ct);
            var requested = request.Allergens.ToDictionary(a => a.AllergenId, a => a.Presence.Trim());
            foreach (var row in allergens)
            {
                if (requested.Remove(row.AllergenId, out var presence))
                {
                    row.Presence = presence;
                }
                else
                {
                    _db.FoodAllergens.Remove(row);
                }
            }
            foreach (var (id, presence) in requested)
            {
                _db.FoodAllergens.Add(new FoodAllergen { Food = food, AllergenId = id, Presence = presence });
            }

            List<FoodDiet> diets = food.Id == 0 ? [] :
                await _db.FoodDiets.Where(d => d.FoodId == food.Id).ToListAsync(ct);
            ReplaceLinks(_db.FoodDiets, diets, request.DietIds, d => d.DietId,
                id => new FoodDiet { Food = food, DietId = id });
            return null;
        }
    }

    public sealed record FoodAllergenDto(int AllergenId, [Required, MaxLength(16)] string Presence);

    public sealed record FoodRequest(
        [Required, MaxLength(128)] string Name,
        string? ImageLink,
        [Range(1, short.MaxValue)] short CategoryId,
        [Range(typeof(decimal), "0", "100")] [property: JsonRequired] decimal ProteinsGPer100g,
        [Range(typeof(decimal), "0", "100")] [property: JsonRequired] decimal FatsGPer100g,
        [Range(typeof(decimal), "0", "100")] [property: JsonRequired] decimal CarbohydratesGPer100g,
        [Range(typeof(decimal), "0", "99999999.99")] [property: JsonRequired] decimal CaloriesKcalPer100g,
        [Required] List<FoodAllergenDto> Allergens,
        [Required] List<int> DietIds);

    public sealed record FoodDto(
        long Id, string Name, string? ImageLink, short CategoryId,
        decimal ProteinsGPer100g, decimal FatsGPer100g, decimal CarbohydratesGPer100g,
        decimal CaloriesKcalPer100g, List<FoodAllergenDto> Allergens, List<int> DietIds);
}
