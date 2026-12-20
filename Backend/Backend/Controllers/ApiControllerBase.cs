using Backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Backend.Controllers
{
    [ApiController]
    [Authorize]
    [ApiDatabaseErrors]
    public abstract class ApiControllerBase : Controller
    {
        // Keep existing join rows when a client sends the same selection again.
        protected static void ReplaceLinks<TEntity, TKey>(DbSet<TEntity> table, IEnumerable<TEntity> current,
            IEnumerable<TKey> requested, Func<TEntity, TKey> key, Func<TKey, TEntity> create)
            where TEntity : class where TKey : notnull
        {
            var remaining = requested.ToHashSet();
            foreach (var row in current)
            {
                if (!remaining.Remove(key(row)))
                {
                    table.Remove(row);
                }
            }

            table.AddRange(remaining.Select(create));
        }
    }

    // Catalog writes use the same PostgreSQL role as /api/me.
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class CatalogAdminAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var http = context.HttpContext;
            var db = http.RequestServices.GetRequiredService<ApplicationDbContext>();
            var account = await ApplicationUsers.ResolveAsync(db, http.User, http.RequestAborted);
            if (!ApplicationUsers.IsAdmin(account))
            {
                context.Result = new ForbidResult();
            }
        }
    }

    [AttributeUsage(AttributeTargets.Class, Inherited = true)]
    public sealed class ApiDatabaseErrorsAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            ObjectResult? result;
            if (context.Exception is DbUpdateConcurrencyException)
            {
                result = new ConflictObjectResult("The data changed. Reload it and retry.");
            }
            else
            {
                var databaseError = context.Exception.GetBaseException() as PostgresException;
                result = MapError(databaseError, context.HttpContext.Request.Method);
            }

            if (result is null)
            {
                return;
            }

            context.Result = result;
            context.ExceptionHandled = true;
        }

        private static ObjectResult? MapError(PostgresException? error, string method)
        {
            switch (error?.SqlState)
            {
                case PostgresErrorCodes.UniqueViolation:
                    return new ConflictObjectResult("That value already exists.");
                case PostgresErrorCodes.ForeignKeyViolation when HttpMethods.IsDelete(method):
                    return new ConflictObjectResult("Other records still use this item.");
                case PostgresErrorCodes.ForeignKeyViolation:
                    return new BadRequestObjectResult("A referenced item does not exist.");
                case PostgresErrorCodes.NotNullViolation when HttpMethods.IsDelete(method) &&
                    error.TableName == "servings" && error.ColumnName == "recipe_id":
                    return new ConflictObjectResult("A saved serving still references this recipe.");
                case PostgresErrorCodes.NumericValueOutOfRange:
                    return new BadRequestObjectResult("A number exceeds the supported range.");
                case PostgresErrorCodes.SerializationFailure:
                case PostgresErrorCodes.DeadlockDetected:
                    return new ConflictObjectResult("The data changed. Reload it and retry.");
                default:
                    return null;
            }
        }
    }
}
