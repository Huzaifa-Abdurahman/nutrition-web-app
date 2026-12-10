using Nutritionapp.Components;
using NutritionCalculatorApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<DietPlanService>();
builder.Services.AddScoped<FoodDiaryService>();

builder.Services.AddScoped<NutritionCalculatorService>();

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

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
