using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public sealed class UsersController : Controller
    {
        private readonly IHttpClientFactory _clients;

        public UsersController(IHttpClientFactory clients)
        {
            _clients = clients;
        }

        // POST: /api/auth/register
        [AllowAnonymous]
        [HttpPost("register")]
        public Task<IActionResult> Register(LoginRequest request, CancellationToken ct)
        {
            var message = new HttpRequestMessage(HttpMethod.Post, "signup")
            {
                Content = JsonContent.Create(new { email = request.Email, password = request.Password })
            };
            return Forward(message, ct);
        }

        // POST: /api/auth/refresh
        [AllowAnonymous]
        [HttpPost("refresh")]
        public Task<IActionResult> Refresh(RefreshTokenRequest request, CancellationToken ct)
        {
            var message = new HttpRequestMessage(HttpMethod.Post, "token?grant_type=refresh_token")
            {
                Content = JsonContent.Create(new { refresh_token = request.RefreshToken })
            };
            return Forward(message, ct);
        }

        // POST: /api/auth/logout
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(CancellationToken ct)
        {
            var values = Request.Headers.Authorization;
            if (values.Count != 1 ||
                !AuthenticationHeaderValue.TryParse(values[0], out var authorization) ||
                !string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrWhiteSpace(authorization.Parameter) ||
                authorization.Parameter.Any(c => char.IsWhiteSpace(c) || c == ','))
            {
                return Challenge();
            }

            var request = new HttpRequestMessage(HttpMethod.Post, "logout?scope=local");
            request.Headers.Authorization = authorization;
            return await Forward(request, ct);
        }

        private async Task<IActionResult> Forward(HttpRequestMessage request, CancellationToken ct)
        {
            using (request)
            {
                var client = _clients.CreateClient("SupabaseAuth");
                using var response = await client.SendAsync(request, ct);

                if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                {
                    return NoContent();
                }

                return new ContentResult
                {
                    StatusCode = (int)response.StatusCode,
                    ContentType = response.Content.Headers.ContentType?.ToString(),
                    Content = await response.Content.ReadAsStringAsync(ct)
                };
            }
        }
    }

    public sealed record RefreshTokenRequest([Required] string RefreshToken);
}
