using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ECommerceInventory.Data;
using Xunit;

namespace ECommerceInventory.Tests;

public class OrdersIntegrationTests
{
    [Fact]
    public async Task ConcurrentOrders_ShouldPreventOverselling()
    {
        var dbPath = Path.Combine(
            Path.GetTempPath(),
            $"inventory-test-{Guid.NewGuid()}.db");

        try
        {
            using var factory =
                new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.UseEnvironment("Testing");

                    builder.ConfigureServices(services =>
                    {
                        services.RemoveAll<AppDbContext>();

                        services.RemoveAll<
                            DbContextOptions<AppDbContext>>();

                        services.RemoveAll<
                            IDbContextOptionsConfiguration<AppDbContext>>();

                        services.AddDbContext<AppDbContext>(
                            options => options.UseSqlite(
                                $"Data Source={dbPath};Pooling=False"));
                    });
                });

            using var client = factory.CreateClient();

            using (var scope =
                factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();

                await db.Database.EnsureCreatedAsync();
            }

            var request1 = client.PostAsJsonAsync(
                "/api/orders",
                new
                {
                    productId = 1,
                    quantity = 3
                });

            var request2 = client.PostAsJsonAsync(
                "/api/orders",
                new
                {
                    productId = 1,
                    quantity = 3
                });

            var responses = await Task.WhenAll(
                request1, request2);

            Assert.Single(
                responses,
                r => r.StatusCode == HttpStatusCode.OK);

            Assert.Single(
                responses,
                r => r.StatusCode == HttpStatusCode.Conflict);

            using var finalScope =
                factory.Services.CreateScope();

            var finalDb = finalScope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var product = await finalDb.Products
                .FindAsync(1);

            Assert.NotNull(product);

            Assert.Equal(2, product!.Stock);

            Assert.Equal(1, product.Version);

            Assert.Equal(
                1,
                await finalDb.Orders.CountAsync());

            Assert.Equal(
                3,
                await finalDb.Orders.SumAsync(
                    o => o.Quantity));
        }
        finally
        {
            if (File.Exists(dbPath))
            {
                File.Delete(dbPath);
            }
        }
    }
}