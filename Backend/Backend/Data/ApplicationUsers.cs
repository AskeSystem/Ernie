using System.Security.Claims;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

internal static class ApplicationUsers
{
    internal static bool IsAdmin(User? user) =>
        string.Equals(user?.Role, "Admin", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(user?.Role, "Administrator", StringComparison.OrdinalIgnoreCase);

    internal static async Task SyncAsync(ApplicationDbContext db, Guid subject, string email, CancellationToken ct,
        bool updateEmail = false)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var created = await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO public.users (supabase_user_id, login, role)
            VALUES ({subject}, {email}, 'User')
            ON CONFLICT (supabase_user_id) DO NOTHING
            """, ct);

        // Only the request that created this UUID may add samples, even on parallel logins.
        if (created == 1)
        {
            var userId = await db.Users.Where(u => u.SupabaseUserId == subject).Select(u => u.Id).SingleAsync(ct);
            await SampleRecipes.CopyAsync(db, userId, ct);
        }
        else if (updateEmail)
        {
            await db.Users.Where(u => u.SupabaseUserId == subject && u.Login != email)
                .ExecuteUpdateAsync(set => set.SetProperty(u => u.Login, email), ct);
        }

        await tx.CommitAsync(ct);
    }

    // A verified token can belong to a user who signed up before synchronization was added.
    internal static async Task<User?> ResolveAsync(ApplicationDbContext db, ClaimsPrincipal principal, CancellationToken ct)
    {
        if (principal.Identity?.IsAuthenticated != true ||
            !Guid.TryParse(principal.FindFirstValue("sub"), out var subject) || subject == Guid.Empty)
        {
            return null;
        }

        var users = db.Users.AsNoTracking().Where(u => u.SupabaseUserId == subject);
        var user = await users.SingleOrDefaultAsync(ct);
        if (user is not null)
        {
            return user;
        }

        var email = principal.FindFirstValue("email")?.Trim();
        if (string.IsNullOrEmpty(email) || email.Length > 128)
        {
            return null;
        }

        await SyncAsync(db, subject, email, ct);
        return await users.SingleAsync(ct);
    }
}
