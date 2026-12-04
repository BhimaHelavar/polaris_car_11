using Car.SharedKernel.Persistence;
using Car.Web;
using Car.Web.Infrastructure;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

//Program
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCarPlatform();
builder.Services.AddCarAuthentication();
builder.Services.AddCarPersistence(builder.Configuration);

foreach (var module in ModuleCatalog.All)
{
    module.ConfigureServices(builder.Services, builder.Configuration);
}

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

// Every /api/* route is authenticated here, in one place, and again by the fallback policy.
var api = app.MapGroup("/api/v1").RequireAuthorization();
foreach (var module in ModuleCatalog.All)
{
    module.MapEndpoints(api);
}

// Health endpoints are the only anonymous routes besides the Angular files.
app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false }).AllowAnonymous();
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") }).AllowAnonymous();

// Angular routes fall back to index.html. API and health paths never do.
app.MapFallbackToFile("{*path:regex(^(?!api/|health).*$)}", "index.html").AllowAnonymous();

// Temporary: the first slice that adds migrations replaces this (see docs/decisions/0002).
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<CarDbContext>().Database.EnsureCreated();
}

app.Run();

public partial class Program
{
}
