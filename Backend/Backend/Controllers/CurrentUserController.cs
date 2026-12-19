using Backend.Data;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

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

            var owner = await ApplicationUsers.ResolveAsync(_database, User, context.HttpContext.RequestAborted);
            if (owner is null)
            {
                context.Result = Forbid();
                return;
            }

            CurrentUserId = owner.Id;
            await next();
        }
    }
}
