using Backend.DTO;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [Route("api/profile")]
    public sealed class NutritionProfilesController : CurrentUserController
    {
        private readonly ApplicationDbContext _db;

        public NutritionProfilesController(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        // GET: /api/profile
        [HttpGet]
        public async Task<ActionResult<NutritionProfileDto>> Get(CancellationToken ct)
        {
            var profile = await _db.NutritionProfiles.Where(p => p.OwnerId == CurrentUserId)
                .AsNoTracking()
                .SingleOrDefaultAsync(ct);

            if (profile is null)
            {
                return NotFound();
            }

            return Ok(ToDto(profile));
        }

        // POST: /api/profile
        [HttpPost]
        public async Task<ActionResult<NutritionProfileDto>> Create(NutritionProfileDto request, CancellationToken ct)
        {
            if (request.MealsPerDay == 0)
            {
                return BadRequest("Meals per day must be positive.");
            }

            if (await _db.NutritionProfiles.AnyAsync(p => p.OwnerId == CurrentUserId, ct))
            {
                return Conflict("A nutrition profile already exists.");
            }

            var profile = new NutritionProfile { OwnerId = CurrentUserId };
            ApplyTargets(profile, request);
            _db.NutritionProfiles.Add(profile);
            await _db.SaveChangesAsync(ct);
            return CreatedAtAction(nameof(Get), ToDto(profile));
        }

        // PUT: /api/profile
        [HttpPut]
        public async Task<ActionResult<NutritionProfileDto>> Update(
            [FromBody] NutritionProfileDto request,
            CancellationToken ct)
        {
            var profile = await _db.NutritionProfiles.Where(p => p.OwnerId == CurrentUserId)
                .SingleOrDefaultAsync(ct);

            if (profile is null)
            {
                return NotFound();
            }

            if (request.MealsPerDay == 0)
            {
                return BadRequest("Meals per day must be positive.");
            }

            ApplyTargets(profile, request);
            await _db.SaveChangesAsync(ct);

            return Ok(ToDto(profile));
        }

        private static void ApplyTargets(
            NutritionProfile profile,
            NutritionProfileDto request)
        {
            profile.DailyCaloriesTarget = request.DailyCaloriesTarget;
            profile.DailyProteinsTargetG = request.DailyProteinsTargetG;
            profile.DailyFatsTargetG = request.DailyFatsTargetG;
            profile.DailyCarbohydratesTargetG = request.DailyCarbohydratesTargetG;
            profile.MealsPerDay = request.MealsPerDay;
        }

        private static NutritionProfileDto ToDto(NutritionProfile profile)
        {
            return new(
                profile.DailyCaloriesTarget,
                profile.DailyProteinsTargetG,
                profile.DailyFatsTargetG,
                profile.DailyCarbohydratesTargetG,
                profile.MealsPerDay);
        }
    }
}
