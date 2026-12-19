using System.Security.Claims;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

internal static class ApplicationUsers
{
    // The unique Supabase UUID also covers concurrent logins and first requests.
    internal static Task SyncAsync(ApplicationDbContext db, Guid subject, string email, CancellationToken ct,
        bool updateEmail = false)
    {
        return db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO public.users (supabase_user_id, login, role)
            VALUES ({subject}, {email}, 'User')
            ON CONFLICT (supabase_user_id) DO UPDATE SET login = EXCLUDED.login
            WHERE {updateEmail} AND users.login IS DISTINCT FROM EXCLUDED.login
            """, ct);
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
