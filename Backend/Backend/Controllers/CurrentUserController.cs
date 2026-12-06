using Backend.Data;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    public abstract class CurrentUserController : ApiControllerBase
    {
        private readonly ApplicationDbContext _database;

        protected CurrentUserController(ApplicationDbContext database)
        {
            _database = database;
        }

        protected int CurrentUserId { get; private set; }

        [NonAction]
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (User.IsInRole("Administrator") || User.IsInRole("Admin"))
            {
                context.Result = Forbid();
                return;
            }

            var subjectClaim = User.FindFirst("sub")?.Value;
            if (!Guid.TryParse(subjectClaim, out var subject) || subject == Guid.Empty)
            {
                context.Result = Forbid();
                return;
            }

            var owner = await _database.Users.AsNoTracking().Where(u => u.SupabaseUserId == subject)
                .Select(u => (int?)u.Id).SingleOrDefaultAsync(context.HttpContext.RequestAborted);
            if (!owner.HasValue)
            {
                context.Result = NotFound("No application user is linked to this Supabase account.");
                return;
            }

            CurrentUserId = owner.Value;
            await next();
        }
    }
}
