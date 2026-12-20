using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Backend.Controllers;

internal static class SupabaseResponse
{
    // Supabase returns the user directly for pending confirmations, or inside a session.
    private sealed record AuthData(Guid Id, string? Email, JsonElement[]? Identities, AuthData? User,
        [property: JsonPropertyName("access_token")] string? AccessToken);

    internal static async Task<IActionResult> ReadAsync(HttpResponseMessage response, ApplicationDbContext db,
        CancellationToken ct, bool signup = false, bool logout = false)
    {
        if (logout && response.StatusCode == HttpStatusCode.NoContent)
        {
            return new NoContentResult();
        }

        var body = await response.Content.ReadAsStringAsync(ct);
        var result = new ContentResult
        {
            StatusCode = (int)response.StatusCode,
            ContentType = response.Content.Headers.ContentType?.ToString(),
            Content = body
        };
        if (!response.IsSuccessStatusCode || logout)
        {
            return result;
        }

        AuthData? data;
        try
        {
            data = JsonSerializer.Deserialize<AuthData>(body, JsonSerializerOptions.Web);
        }
        catch (JsonException)
        {
            return InvalidResponse();
        }

        var user = data?.User ?? data;
        var hasSession = !string.IsNullOrWhiteSpace(data?.AccessToken);
        // A repeated signup can return a masked user with a random ID and no identities.
        if (signup && !hasSession && user?.Identities is { Length: 0 })
        {
            return new ConflictObjectResult("Registration could not be completed. Try signing in or resetting your password.");
        }

        var email = user?.Email?.Trim();
        if (user is null || user.Id == Guid.Empty || string.IsNullOrEmpty(email) || email.Length > 128)
        {
            return InvalidResponse();
        }

        try
        {
            // Only a fresh Supabase session can change an existing login. Never copy a role from metadata.
            await ApplicationUsers.SyncAsync(db, user.Id, email, ct, updateEmail: hasSession);
        }
        catch (Exception ex) when (ex is NpgsqlException or TimeoutException or DbUpdateException)
        {
            return new ObjectResult("Supabase accepted the request, but the application account could not be saved. " +
                "Sign in again when the database is available.")
            {
                StatusCode = StatusCodes.Status503ServiceUnavailable
            };
        }

        return result;
    }

    private static ObjectResult InvalidResponse() =>
        new("Supabase did not return a valid application user.") { StatusCode = StatusCodes.Status502BadGateway };
}
