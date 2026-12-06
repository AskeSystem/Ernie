using System.ComponentModel.DataAnnotations;
using System.Data;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [Route("api/profile/preferences")]
    public sealed class PreferencesController : CurrentUserController
    {
        private readonly ApplicationDbContext _db;

        public PreferencesController(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        // GET: /api/profile/preferences
        [HttpGet]
        public async Task<ActionResult<PreferencesDto>> Get(CancellationToken ct)
        {
            var result = await _db.Users.AsSplitQuery().Where(u => u.Id == CurrentUserId)
                .Select(u => new PreferencesDto(
                    _db.UserAllergens
                        .Where(link => link.UserId == u.Id)
                        .OrderBy(link => link.AllergenId)
                        .Select(link => link.AllergenId)
                        .ToList(),
                    _db.UserDiets
                        .Where(link => link.UserId == u.Id)
                        .OrderBy(link => link.DietId)
                        .Select(link => link.DietId)
                        .ToList(),
                    _db.AvoidedFoods
                        .Where(link => link.UserId == u.Id)
                        .OrderBy(link => link.FoodId)
                        .Select(link => link.FoodId)
                        .ToList()))
                .SingleOrDefaultAsync(ct);
            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        // PUT: /api/profile/preferences
        [HttpPut]
        public async Task<IActionResult> Update(PreferencesDto request, CancellationToken ct)
        {
            var userId = CurrentUserId;
            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

            var allergenLinks = await _db.UserAllergens.Where(link => link.UserId == userId).ToListAsync(ct);
            ReplaceLinks(_db.UserAllergens, allergenLinks,
                request.AllergenIds, x => x.AllergenId, id => new UserAllergen { UserId = userId, AllergenId = id });

            var dietLinks = await _db.UserDiets.Where(link => link.UserId == userId).ToListAsync(ct);
            ReplaceLinks(_db.UserDiets, dietLinks,
                request.DietIds, x => x.DietId, id => new UserDiet { UserId = userId, DietId = id });

            var foodLinks = await _db.AvoidedFoods.Where(link => link.UserId == userId).ToListAsync(ct);
            ReplaceLinks(_db.AvoidedFoods, foodLinks,
                request.AvoidedFoodIds, x => x.FoodId, id => new AvoidedFood { UserId = userId, FoodId = id });
            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return NoContent();
        }
    }

    public sealed record PreferencesDto(
        [Required] List<int> AllergenIds, [Required] List<int> DietIds, [Required] List<long> AvoidedFoodIds);
}
