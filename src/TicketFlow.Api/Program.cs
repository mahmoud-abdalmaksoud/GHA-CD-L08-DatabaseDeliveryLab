using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using TicketFlow.Api.Data;
using TicketFlow.Api.Models;
using TicketFlow.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("TicketFlowDb")
    ?? throw new InvalidOperationException("Connection string 'TicketFlowDb' is required.");

builder.Services.AddDbContext<TicketFlowDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IEventRepository, EfEventRepository>();

builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy("Process is alive"), tags: ["live"])
    .AddDbContextCheck<TicketFlowDbContext>("sqlserver", tags: ["ready"]);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();
app.UseCors();

// IMPORTANT (CD Ch.12): Do NOT call context.Database.Migrate() at app startup!
// Migrations run as an explicit, backed-up, least-privilege CD pipeline step.

static Task WriteHealthJson(HttpContext context, HealthReport report)
{
    context.Response.ContentType = "application/json";
    var payload = new
    {
        status = report.Status.ToString(),
        checks = report.Entries.Select(e => new
        {
            name = e.Key,
            status = e.Value.Status.ToString(),
            durationMs = Math.Round(e.Value.Duration.TotalMilliseconds, 1)
        })
    };
    return context.Response.WriteAsync(JsonSerializer.Serialize(payload));
}

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = r => r.Tags.Contains("live"),
    ResponseWriter = WriteHealthJson
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = r => r.Tags.Contains("ready"),
    ResponseWriter = WriteHealthJson
});

app.MapGet("/api/version", (IConfiguration config) => Results.Ok(new
{
    service = "TicketFlow.Api",
    version = config["APP_VERSION"] ?? "0.1.0-local",
    environment = config["APP_ENVIRONMENT"] ?? app.Environment.EnvironmentName
}));

app.MapGet("/api/categories", async (IEventRepository repo, CancellationToken ct) =>
    Results.Ok(await repo.GetCategoriesAsync(ct)));

app.MapGet("/api/events", async (IEventRepository repo, CancellationToken ct) =>
    Results.Ok(await repo.GetEventsAsync(ct)));

app.MapPost("/api/events", async (CreateEventRequest req, IEventRepository repo, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(req.Title) || req.Price < 0)
        return Results.BadRequest(new { error = "Valid Title and non-negative Price are required." });

    var created = await repo.CreateEventAsync(req.Title.Trim(), req.Price, req.CategoryId, ct);
    return Results.Created($"/api/events/{created.Id}", created);
});

app.MapDelete("/api/events/{id:int}", async (int id, IEventRepository repo, CancellationToken ct) =>
{
    var deleted = await repo.DeleteEventAsync(id, ct);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.MapGet("/api/orders", async (IEventRepository repo, CancellationToken ct) =>
    Results.Ok(await repo.GetOrdersAsync(ct)));

app.MapPost("/api/orders", async (CreateOrderRequest req, IEventRepository repo, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(req.CustomerName) || req.Quantity <= 0)
        return Results.BadRequest(new { error = "Valid CustomerName and positive Quantity are required." });

    var order = await repo.CreateOrderAsync(req.EventItemId, req.CustomerName.Trim(), req.Quantity, ct);
    return order is null
        ? Results.NotFound(new { error = $"Event {req.EventItemId} not found." })
        : Results.Created($"/api/orders/{order.Id}", order);
});

app.Run();

public record CreateEventRequest(string Title, decimal Price, int CategoryId);
public record CreateOrderRequest(int EventItemId, string CustomerName, int Quantity);
