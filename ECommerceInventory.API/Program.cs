
using ECommerceInventory.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register Controllers
builder.Services.AddControllers();

// Configure SQLite Database
var connectionString =
    builder.Configuration.GetConnectionString(
        "DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is missing.");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(connectionString);
});

// Configure OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Development Environment
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Map API Controllers
app.MapControllers();

// Start Application
app.Run();


public partial class Program { }
