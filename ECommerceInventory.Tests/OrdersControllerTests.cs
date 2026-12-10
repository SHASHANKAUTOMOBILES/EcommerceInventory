using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ECommerceInventory.Controllers;
using ECommerceInventory.Data;
using ECommerceInventory.Models;
using Xunit;

namespace ECommerceInventory.Tests;

public class OrdersControllerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;
    private readonly OrdersController _controller;

    public OrdersControllerTests()
    {
        _connection = new SqliteConnection(
            "Data Source=:memory:");

        _connection.Open();

        var options =
            new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

        _context = new AppDbContext(options);

        _context.Database.EnsureCreated();

        _controller = new OrdersController(_context);
    }

    [Fact]
    public async Task ValidOrder_ShouldSucceed()
    {
        var result = await _controller.PlaceOrder(
            new OrderRequest
            {
                ProductId = 1,
                Quantity = 2
            });

        Assert.IsType<OkObjectResult>(result);

        var order = await _context.Orders.SingleAsync();

        Assert.Equal(2, order.Quantity);
        Assert.Equal(90000m, order.TotalAmount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task InvalidQuantity_ShouldFail(
        int quantity)
    {
        var result = await _controller.PlaceOrder(
            new OrderRequest
            {
                ProductId = 1,
                Quantity = quantity
            });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Empty(await _context.Orders.ToListAsync());
    }

    [Fact]
    public async Task InvalidProduct_ShouldReturnNotFound()
    {
        var result = await _controller.PlaceOrder(
            new OrderRequest
            {
                ProductId = 999,
                Quantity = 1
            });

        Assert.IsType<NotFoundObjectResult>(result);
        Assert.Empty(await _context.Orders.ToListAsync());
    }

    [Fact]
    public async Task InsufficientStock_ShouldFail()
    {
        var result = await _controller.PlaceOrder(
            new OrderRequest
            {
                ProductId = 1,
                Quantity = 10
            });

        Assert.IsType<ConflictObjectResult>(result);

        var product = await _context.Products.FindAsync(1);

        Assert.Equal(5, product!.Stock);
        Assert.Equal(0, product.Version);
        Assert.Empty(await _context.Orders.ToListAsync());
    }

    [Fact]
    public async Task Order_ShouldReduceStock()
    {
        var result = await _controller.PlaceOrder(
            new OrderRequest
            {
                ProductId = 1,
                Quantity = 3
            });

        Assert.IsType<OkObjectResult>(result);

        _context.ChangeTracker.Clear();

        var product = await _context.Products.FindAsync(1);

        Assert.Equal(2, product!.Stock);
    }

    [Fact]
    public async Task Order_ShouldIncreaseVersion()
    {
        var result = await _controller.PlaceOrder(
            new OrderRequest
            {
                ProductId = 1,
                Quantity = 1
            });

        Assert.IsType<OkObjectResult>(result);

        _context.ChangeTracker.Clear();

        var product = await _context.Products.FindAsync(1);

        Assert.Equal(1, product!.Version);
    }

    [Fact]
    public async Task MultipleOrders_ShouldPreventOverselling()
    {
        var first = await _controller.PlaceOrder(
            new OrderRequest
            {
                ProductId = 1,
                Quantity = 3
            });

        var second = await _controller.PlaceOrder(
            new OrderRequest
            {
                ProductId = 1,
                Quantity = 3
            });

        Assert.IsType<OkObjectResult>(first);
        Assert.IsType<ConflictObjectResult>(second);

        _context.ChangeTracker.Clear();

        var product = await _context.Products.FindAsync(1);

        Assert.Equal(2, product!.Stock);
        Assert.Equal(1, product.Version);
        Assert.Equal(1, await _context.Orders.CountAsync());
    }

    [Fact]
    public async Task ConcurrentUpdate_ShouldRejectStaleVersion()
    {
        var options =
            new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

        using var secondContext = new AppDbContext(options);

        var firstProduct =
            await _context.Products.FindAsync(1);

        var secondProduct =
            await secondContext.Products.FindAsync(1);

        firstProduct!.Stock -= 3;
        firstProduct.Version++;

        await _context.SaveChangesAsync();

        secondProduct!.Stock -= 3;
        secondProduct.Version++;

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
            () => secondContext.SaveChangesAsync());

        _context.ChangeTracker.Clear();

        var finalProduct =
            await _context.Products.FindAsync(1);

        Assert.Equal(2, finalProduct!.Stock);
        Assert.Equal(1, finalProduct.Version);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}