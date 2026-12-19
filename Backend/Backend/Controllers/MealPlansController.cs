using System.ComponentModel.DataAnnotations;
using Backend.Data;
using Backend.Services.MealPlanning;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/meal-plans")]
    public sealed class MealPlansController : CurrentUserController
    {
        private readonly IMealPlanActions? _planner;

        public MealPlansController(ApplicationDbContext db, IMealPlanActions? planner = null) : base(db)
        {
            _planner = planner;
        }

        // GET: /api/meal-plans
        [HttpGet]
        public Task<ActionResult<List<SavedPlan>>> List(CancellationToken ct)
        {
            return Dispatch(p => p.List(CurrentUserId, ct));
        }

        // GET: /api/meal-plans/{date}
        [HttpGet("{date}")]
        public Task<ActionResult<PlanDto>> Get(DateOnly date, CancellationToken ct)
        {
            return Dispatch(p => p.Get(CurrentUserId, date, ct));
        }

        // POST: /api/meal-plans/{date}/generate
        [HttpPost("{date}/generate")]
        public async Task<ActionResult<GeneratedMealPlan>> Generate(
            DateOnly date,
            CancellationToken ct,
            [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] GenerateMealPlanRequest? request = null)
        {
            if (request is not null)
            {
                return MealPlanningService.GenerateMealPlan(
                    date, request.Profile, request.Recipes, request.Foods, ct: ct);
            }

            // Preserve the original bodyless call for projects with a registered planner.
            if (_planner is null)
            {
                return BadRequest("Provide profile, recipes and foods in the request body.");
            }

            var result = await _planner.Generate(CurrentUserId, date, ct);
            return result.Result ?? Ok(result.Value);
        }

        // GET: /api/meal-plans/alternatives
        [HttpGet("alternatives")]
        public async Task<ActionResult<List<MealAlternative>>> Alternatives([FromQuery, Required] string mealType, CancellationToken ct)
        {
            var type = mealType.Trim().ToLowerInvariant();
            if (type is not ("breakfast" or "lunch" or "dinner" or "snack"))
            {
                return BadRequest("Unknown meal type.");
            }

            return await Dispatch(p => p.Alternatives(CurrentUserId, type, ct));
        }

        // POST: /api/meal-plans/{date}/preview
        [HttpPost("{date}/preview")]
        public Task<ActionResult<PlanDto>> Preview(DateOnly date, PlanRequest request, CancellationToken ct)
        {
            return Dispatch(p => p.Preview(CurrentUserId, date, request, ct));
        }

        // PUT: /api/meal-plans/{date}
        [HttpPut("{date}")]
        public Task<ActionResult<PlanDto>> Save(DateOnly date, PlanRequest request, CancellationToken ct)
        {
            return Dispatch(p => p.Save(CurrentUserId, date, request, ct));
        }

        // DELETE: /api/meal-plans/{date}
        [HttpDelete("{date}")]
        public async Task<IActionResult> Delete(DateOnly date, CancellationToken ct)
        {
            if (_planner is null)
            {
                return Problem(statusCode: StatusCodes.Status501NotImplemented,
                    title: "Meal plan storage is not available in this backend.");
            }

            var deleted = await _planner.Delete(CurrentUserId, date, ct);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }

        private async Task<ActionResult<T>> Dispatch<T>(Func<IMealPlanActions, Task<ActionResult<T>>> action)
        {
            if (_planner is null)
            {
                return Problem(
                    statusCode: StatusCodes.Status501NotImplemented,
                    title: "Meal planning is not available in this backend.");
            }

            return await action(_planner);
        }
    }

    // Optional server-side planner and saved-plan store.
    public interface IMealPlanActions
    {
        Task<ActionResult<List<SavedPlan>>> List(int ownerId, CancellationToken ct);
        Task<ActionResult<PlanDto>> Get(int ownerId, DateOnly date, CancellationToken ct);
        Task<ActionResult<PlanDto>> Generate(int ownerId, DateOnly date, CancellationToken ct);
        Task<ActionResult<List<MealAlternative>>> Alternatives(int ownerId, string mealType, CancellationToken ct);
        Task<ActionResult<PlanDto>> Preview(int ownerId, DateOnly date, PlanRequest request, CancellationToken ct);
        Task<ActionResult<PlanDto>> Save(int ownerId, DateOnly date, PlanRequest request, CancellationToken ct);
        // Delete only the saved plan for (ownerId, date). Return false when no such plan exists.
        Task<bool> Delete(int ownerId, DateOnly date, CancellationToken ct);
    }

    public sealed record MealChoice(long RecipeId, [Range(typeof(decimal), "0.001", "9999999.999", ParseLimitsInInvariantCulture = true)] decimal Portions);
    public sealed record PlanRequest([Required, MinLength(1)] List<MealChoice> Meals, Guid? Version = null) : IValidatableObject
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Meals is not null && Meals.Any(m => m is null || m.RecipeId <= 0 || decimal.Round(m.Portions, 3) != m.Portions))
            {
                yield return new ValidationResult("Each meal needs a recipe ID and portions with up to three decimal places.", [nameof(Meals)]);
            }
        }
    }
    public sealed record SavedPlan(DateOnly Date, Guid Version, int MealCount);
    public sealed record MealAlternative(long RecipeId, string RecipeName, decimal Portions, Nutrients Nutrition);
    public sealed record GoalResult(decimal Actual, decimal? Target, string Status);
    public sealed record GoalResults(GoalResult CaloriesKcal, GoalResult ProteinsG, GoalResult FatsG, GoalResult CarbohydratesG);
    public sealed record PlannedMealDto(int Position, string Type, long RecipeId, string RecipeName, decimal Portions,
        Nutrients Nutrition, List<string> Warnings);
    public sealed record PlanDto(DateOnly Date, Guid? Version, List<PlannedMealDto> Meals, Nutrients Totals, GoalResults Goals,
        string Notice);
}