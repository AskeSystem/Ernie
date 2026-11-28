using System.Security.Claims;
using Backend.Data;
using Backend.DTO;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Authorize]
[Route("api/profile")]
public sealed class NutritionProfilesController(ApplicationDbContext db) : ControllerBase
{

    [HttpGet]
    public async Task<ActionResult<NutritionProfileDto>> Get(CancellationToken ct)
    {
        if (!TryGetSupabaseUserId(out var supabaseUserId))
            return Forbid();

        var profile = await MyProfiles(supabaseUserId)
            .AsNoTracking()
            .SingleOrDefaultAsync(ct);

        if (profile is null)
            return NotFound();

        return Ok(ToDto(profile));
    }
    

    [HttpPut]
    public async Task<ActionResult<NutritionProfileDto>> Update(
        [FromBody] NutritionProfileDto request,
        CancellationToken ct)
    {
        if (!TryGetSupabaseUserId(out var supabaseUserId))
            return Forbid();

        var profile = await MyProfiles(supabaseUserId)
            .SingleOrDefaultAsync(ct);

        if (profile is null)
            return NotFound();

        ApplyTargets(profile, request);
        await db.SaveChangesAsync(ct);

        return Ok(ToDto(profile));
    }

    private bool TryGetSupabaseUserId(out Guid supabaseUserId)
    {
        var claim = User.FindFirst("sub");
        //Console.WriteLine("Claim: " + claim.Value);
        var value = claim?.Value;
        //Console.WriteLine("Value: " + value);
        return Guid.TryParse(value, out supabaseUserId);
    }

    private IQueryable<NutritionProfile> MyProfiles(Guid supabaseUserId) =>
        db.NutritionProfiles.Where(p => p.Owner.SupabaseUserId == supabaseUserId);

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

    private static NutritionProfileDto ToDto(NutritionProfile profile) =>
        new(
            profile.DailyCaloriesTarget,
            profile.DailyProteinsTargetG,
            profile.DailyFatsTargetG,
            profile.DailyCarbohydratesTargetG,
            profile.MealsPerDay);
}