using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using System.Security.Claims;
using Nutritionapp.Components;
using NutritionCalculatorApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Keep local development independent from stale Windows DPAPI keys created
// by another terminal/IDE account, and avoid Event Log permission failures.
if (builder.Environment.IsDevelopment())
{
    builder.Logging.ClearProviders();
    builder.Logging.AddConsole();
    builder.Logging.AddDebug();
    builder.Services.AddDataProtection()
        .UseEphemeralDataProtectionProvider();
}

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorization();

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    })
    .AddCookie(options =>
    {
        options.Cookie.Name = "Nutritionapp.Auth";
        options.LoginPath = "/login";
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
    })
    .AddGoogle(options =>
    {
        // Non-empty placeholders let the rest of the application start before
        // local Google credentials are configured. The /auth/google endpoint
        // checks the real configuration before issuing a challenge.
        options.ClientId = builder.Configuration["Authentication:Google:ClientId"]
            ?? "not-configured";
        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]
            ?? "not-configured";
        options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.SaveTokens = false;

        options.Events.OnCreatingTicket = async context =>
        {
            if (!context.User.TryGetProperty("verified_email", out var verifiedEmail) ||
                verifiedEmail.ValueKind != System.Text.Json.JsonValueKind.True)
            {
                context.Fail("Google did not return a verified email address.");
                return;
            }

            string googleId = context.User.GetProperty("id").GetString() ?? "";
            string email = context.User.GetProperty("email").GetString() ?? "";
            string fullName = context.User.TryGetProperty("name", out var nameElement)
                ? nameElement.GetString() ?? ""
                : "";

            string requestedRole = context.Properties.Items.TryGetValue(
                "requested_role", out string? role)
                    ? role ?? "User"
                    : "User";

            UserService userService = context.HttpContext.RequestServices
                .GetRequiredService<UserService>();

            var user = await userService.FindOrCreateGoogleUserAsync(
                googleId,
                email,
                fullName,
                requestedRole);

            if (context.Principal?.Identity is ClaimsIdentity identity)
            {
                identity.AddClaim(new Claim("app_user_id", user.Id.ToString()));
                identity.AddClaim(new Claim("app_full_name", user.FullName));
                identity.AddClaim(new Claim(ClaimTypes.Role, user.Role));
            }
        };

        options.Events.OnRemoteFailure = context =>
        {
            context.HandleResponse();
            context.Response.Redirect("/login?googleError=failed");
            return Task.CompletedTask;
        };
    });

builder.Services.AddScoped<DietPlanService>();
builder.Services.AddScoped<FoodDiaryService>();

builder.Services.AddScoped<NutritionCalculatorService>();
builder.Services.AddScoped<CalorieCalculatorService>();

builder.Services.AddScoped<UserProfileService>();
builder.Services.AddScoped<UserService>();

builder.Services.AddScoped<FoodService>();
builder.Services.AddScoped<UserSession>();

builder.Services.AddScoped<MessageService>();

// HTTP client for the USDA food search
builder.Services.AddHttpClient<FoodDataService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStatusCodePagesWithReExecute("/not-found");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapGet("/auth/google", (
    HttpContext context,
    IConfiguration configuration,
    string? returnUrl,
    string? role) =>
{
    string clientId = configuration["Authentication:Google:ClientId"] ?? "";
    string clientSecret = configuration["Authentication:Google:ClientSecret"] ?? "";

    if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
    {
        return Results.Redirect("/login?googleError=not-configured");
    }

    string safeReturnUrl = !string.IsNullOrWhiteSpace(returnUrl) &&
                           returnUrl.StartsWith('/') &&
                           !returnUrl.StartsWith("//") &&
                           !returnUrl.Contains('\\') &&
                           !returnUrl.Any(char.IsControl)
        ? returnUrl
        : "/dashboard";

    string safeRole = string.Equals(
        role,
        "Nutrition",
        StringComparison.OrdinalIgnoreCase)
            ? "Nutrition"
            : "User";

    AuthenticationProperties properties = new()
    {
        RedirectUri = safeReturnUrl
    };
    properties.Items["requested_role"] = safeRole;

    return Results.Challenge(
        properties,
        new[] { GoogleDefaults.AuthenticationScheme });
});

app.MapGet("/auth/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/");
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
