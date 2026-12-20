using Backend.Data;
using Backend.DTO;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Backend.Controllers;

[Route("api/meal-plans")]
public sealed class MealPlansController(ApplicationDbContext db, MealPlanService service) : CurrentUserController(db)
{
    [HttpGet]
    public Task<List<SavedMealPlan>> GetPlans(CancellationToken ct) =>
        service.GetPlans(CurrentUserId, ct);

    [HttpGet("{date}")]
    public Task<ActionResult<MealPlanDto>> GetPlan(DateOnly date, CancellationToken ct) =>
        service.GetPlan(CurrentUserId, date, ct);

    [HttpPost("{date}/generate")]
    public Task<ActionResult<MealPlanDto>> Generate(DateOnly date, CancellationToken ct,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] GenerateMealPlanRequest? request = null) =>
        service.Generate(CurrentUserId, date, request, ct);

    [HttpGet("alternatives")]
    public Task<ActionResult<List<MealAlternative>>> GetAlternatives([FromQuery] string? type, CancellationToken ct)
    {
        // Older clients sent the query parameter as mealType.
        type ??= Request.Query["mealType"].FirstOrDefault();
        return service.GetAlternatives(CurrentUserId, type, ct);
    }

    [HttpPost("{date}/preview")]
    public Task<ActionResult<MealPlanDto>> Preview(DateOnly date, MealPlanRequest request, CancellationToken ct) =>
        service.Preview(CurrentUserId, date, request, ct);

    [HttpPut("{date}")]
    public Task<ActionResult<MealPlanDto>> SavePlan(DateOnly date, MealPlanRequest request, CancellationToken ct) =>
        service.SavePlan(CurrentUserId, date, request, ct);

    [HttpDelete("{date}")]
    public async Task<IActionResult> DeletePlan(DateOnly date, CancellationToken ct) =>
        await service.DeletePlan(CurrentUserId, date, ct) ? NoContent() : NotFound();
}
