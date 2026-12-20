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
                return Ok(new NutritionProfileDto(0, 0, 0, 0, 3));
            }

            return Ok(ToDto(profile));
        }

        // POST: /api/profile
        [HttpPost]
        public Task<ActionResult<NutritionProfileDto>> Create(NutritionProfileDto request, CancellationToken ct)
        {
            return Save(request, createOnly: true, ct);
        }

        // PUT: /api/profile
        [HttpPut]
        public Task<ActionResult<NutritionProfileDto>> Update(NutritionProfileDto request, CancellationToken ct)
        {
            return Save(request, createOnly: false, ct);
        }

        private async Task<ActionResult<NutritionProfileDto>> Save(
            NutritionProfileDto request, bool createOnly, CancellationToken ct)
        {
            if (request.MealsPerDay is < 1 or > 6)
            {
                return BadRequest("Meals per day must be between 1 and 6.");
            }

            var profile = await _db.NutritionProfiles.SingleOrDefaultAsync(p => p.OwnerId == CurrentUserId, ct);
            var isNew = profile is null;
            if (profile is null)
            {
                profile = new NutritionProfile { OwnerId = CurrentUserId };
                _db.NutritionProfiles.Add(profile);
            }
            else if (createOnly)
            {
                return Conflict("A nutrition profile already exists.");
            }

            ApplyTargets(profile, request);
            await _db.SaveChangesAsync(ct);

            return isNew ? CreatedAtAction(nameof(Get), ToDto(profile)) : Ok(ToDto(profile));
        }

        private static void ApplyTargets(
            NutritionProfile profile,
            NutritionProfileDto request)
        {
            profile.DailyCaloriesTarget = NormalizeTarget(request.DailyCaloriesTarget);
            profile.DailyProteinsTargetG = NormalizeTarget(request.DailyProteinsTargetG);
            profile.DailyFatsTargetG = NormalizeTarget(request.DailyFatsTargetG);
            profile.DailyCarbohydratesTargetG = NormalizeTarget(request.DailyCarbohydratesTargetG);
            profile.MealsPerDay = request.MealsPerDay;
        }

        // Match PostgreSQL numeric(10,2) before returning the saved profile.
        private static decimal NormalizeTarget(decimal? value) =>
            decimal.Round(value ?? 0m, 2, MidpointRounding.AwayFromZero);

        private static NutritionProfileDto ToDto(NutritionProfile profile)
        {
            return new(
                profile.DailyCaloriesTarget ?? 0,
                profile.DailyProteinsTargetG ?? 0,
                profile.DailyFatsTargetG ?? 0,
                profile.DailyCarbohydratesTargetG ?? 0,
                profile.MealsPerDay);
        }
    }
}
