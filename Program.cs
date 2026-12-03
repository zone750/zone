using Microsoft.AspNetCore.Authentication.Cookies;
using youzone.Models;
using youzone.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSingleton<DiecastCatalogService>();
builder.Services.AddSingleton<UserService>();

// Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/SignIn";
        options.LogoutPath = "/SignOut";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// API Endpoints for frontend cart and orders
app.MapGet("/api/cars", (DiecastCatalogService catalog, string? q, string? category) =>
{
    return Results.Ok(catalog.QueryCars(q, category));
});

app.MapGet("/api/cars/{id:int}", (DiecastCatalogService catalog, int id) =>
{
    var car = catalog.GetCarById(id);
    return car is not null ? Results.Ok(car) : Results.NotFound();
});

app.MapPost("/api/order", (DiecastCatalogService catalog, OrderModel order) =>
{
    if (string.IsNullOrWhiteSpace(order.CustomerName) || string.IsNullOrWhiteSpace(order.Address))
    {
        return Results.BadRequest(new { message = "Name and address are required." });
    }
    var placed = catalog.PlaceOrder(order);
    return Results.Ok(placed);
});

app.MapRazorPages().WithStaticAssets();

app.Run();
