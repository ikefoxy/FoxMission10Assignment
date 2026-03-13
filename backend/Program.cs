using BowlingLeagueApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add controller support for our API endpoints.
builder.Services.AddControllers();

// Allow the Vite frontend to call this API during development.
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendOnly", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174", "http://localhost:5175")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Build an absolute path so the DB works even if dotnet is started from different folders.
var dbPath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "BowlingLeague.sqlite"));
var connectionString = $"Data Source={dbPath}";

// Point EF Core at the SQLite file included in this project repo.
builder.Services.AddDbContext<BowlingLeagueContext>(options => options.UseSqlite(connectionString));

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("FrontendOnly");
app.MapControllers();

app.Run();
