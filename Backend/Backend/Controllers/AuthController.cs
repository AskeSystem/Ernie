using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;
using Backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

public sealed class LoginRequest
{
    [Required, EmailAddress, MaxLength(128)]
    public required string Email { get; init; }

    [Required]
    public required string Password { get; init; }
}

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IHttpClientFactory clients, ApplicationDbContext database) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var client = clients.CreateClient("SupabaseAuth");

        using var response = await client.PostAsJsonAsync(
            "token?grant_type=password",
            new { email = request.Email, password = request.Password },
            cancellationToken);

        return await SupabaseResponse.ReadAsync(response, database, cancellationToken);
    }
}
