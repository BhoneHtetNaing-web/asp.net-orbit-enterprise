using Microsoft.EntityFrameworkCore;
using ORBIT.Infrastructure;
using ORBIT.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. Application Services
// ==========================================

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ==========================================
// 2. Infrastructure Services
// ==========================================

builder.Services.AddInfrastructure(builder.Configuration);

// ==========================================
// 3. Build Application
// ==========================================

var app = builder.Build();

// ==========================================
// 4. HTTP Pipeline
// ==========================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// ==========================================
// 5. Health Endpoints
// ==========================================

// Application liveness
app.MapGet("/health/live", () =>
{
    return Results.Ok(new
    {
        status = "Healthy",
        application = "ORBIT Enterprise API"
    });
});

// Database readiness
app.MapGet("/health/ready", async (
    OrbitDbContext db,
    CancellationToken cancellationToken) =>
{
    try
    {
        var connected = await db.Database.CanConnectAsync(
            cancellationToken);

        if (!connected)
        {
            return Results.Json(
                new { status = "Unhealthy", database = "Disconnected" },
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        return Results.Ok(new
        {
            status = "Healthy",
            database = "Connected",
            provider = "PostgreSQL"
        });
    }
    catch
    {
        return Results.Json(
            new { status = "Unhealthy", database = "Unavailable" },
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

// ==========================================
// 6. Controllers
// ==========================================

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

// ==========================================
// 7. Run Application
// ==========================================

app.Run();