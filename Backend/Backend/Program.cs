using System.Security.Claims;
using Backend.Data;
using Backend.Controllers;
using Backend.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Missing connection string 'DefaultConnection'.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddScoped<MealPlanService>();

var authority = builder.Configuration["Supabase:Authority"]?.TrimEnd('/')
    ?? throw new InvalidOperationException("Missing Supabase:Authority.");

var audience = builder.Configuration["Supabase:Audience"]
    ?? throw new InvalidOperationException("Missing Supabase:Audience.");

var publishableKey = builder.Configuration["Supabase:PublishableKey"]
    ?? throw new InvalidOperationException("Missing Supabase:PublishableKey.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = authority;
        options.Audience = audience;
        options.MapInboundClaims = false;
        options.TokenValidationParameters.RoleClaimType = "roles";
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ReadReports", policy =>
        policy.RequireAuthenticatedUser().RequireRole("ReportReader"));
});

builder.Services.AddHttpClient("SupabaseAuth", client =>
{
    client.BaseAddress = new Uri($"{authority}/");
    client.DefaultRequestHeaders.Add("apikey", publishableKey);
});

builder.Services.AddOpenApi();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Ernie API v1");
    });
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapGet("/api/me", async (ClaimsPrincipal user, ApplicationDbContext db, CancellationToken ct) =>
{
    var account = await ApplicationUsers.ResolveAsync(db, user, ct);
    if (account is null)
    {
        return Results.Forbid();
    }

    return Results.Ok(new { userId = account.SupabaseUserId, email = account.Login, role = account.Role });
}).RequireAuthorization();

app.Run();
