using System.Security.Claims;
using Backend.Data;
using Backend.DTO;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
//[Authorize]
[Route("api/profile")]
public sealed class NutritionProfilesController(ApplicationDbContext db) : ControllerBase
{

    [HttpGet]
    public async Task<ActionResult<List<NutritionProfileDto>>> GetAll(
        CancellationToken ct)
    {
        if (!TryGetOwnerId(out var ownerId))
            return Forbid();

        var profile = await db.NutritionProfiles
            .AsNoTracking()
            .SingleOrDefaultAsync(p => p.OwnerId == ownerId, ct);

        if (profile is null)
            return NotFound();

        return Ok(ToDto(profile));
    }
    

    [HttpPut("{id:int}")]
    public async Task<ActionResult<NutritionProfileDto>> Update(
        int id,
        [FromBody] NutritionProfileDto request,
        CancellationToken ct)
    {
        if (!TryGetOwnerId(out var ownerId))
            return Forbid();

        var profile = await db.NutritionProfiles
            .SingleOrDefaultAsync(profile => profile.OwnerId == ownerId, ct);

        if (profile is null)
            return NotFound();

        ApplyTargets(profile, request);
        await db.SaveChangesAsync(ct);

        return Ok(ToDto(profile));
    }

    private bool TryGetOwnerId(out int ownerId)
    {
        ownerId = 1;
        return true;
    }
        

    private IQueryable<NutritionProfile> MyProfiles(int ownerId) =>
        db.NutritionProfiles.Where(profile => profile.OwnerId == ownerId);

    private static void ApplyTargets(
        NutritionProfile profile,
        NutritionProfileDto request)
    {
        profile.DailyCaloriesTarget = request.DailyCaloriesTarget;
        profile.DailyProteinsTargetG = request.DailyProteinsTargetG;
        profile.DailyFatsTargetG = request.DailyFatsTargetG;
        profile.DailyCarbohydratesTargetG = request.DailyCarbohydratesTargetG,
        profile.MealsPerDay = request.MealsPerDay;
    }

    private static NutritionProfileDto ToDto(NutritionProfile profile) =>
        new(
            profile.DailyCaloriesTarget,
            profile.DailyProteinsTargetG,
            profile.DailyFatsTargetG,
            profile.DailyCarbohydratesTargetG,
            profile.MealsPerDay);
}