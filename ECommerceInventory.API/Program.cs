
using ECommerceInventory.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Register API Controllers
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

// Build Application
var app = builder.Build();

// Configure Development Environment
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Interactive API Documentation
    app.MapScalarApiReference();
}

// Map API Controllers
app.MapControllers();

// Start Application
app.Run();

// Required for Integration Testing
public partial class Program { }
