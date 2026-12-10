
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerceInventory.Data;
using ECommerceInventory.Models;

namespace ECommerceInventory.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var orders = await _context.Orders
            .AsNoTracking()
            .ToListAsync();

        return Ok(orders);
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder(
        OrderRequest request)
    {
        if (request.Quantity <= 0)
        {
            return BadRequest("Invalid quantity.");
        }

        var product = await _context.Products
            .FindAsync(request.ProductId);

        if (product == null)
        {
            return NotFound("Product not found.");
        }

        if (product.Stock < request.Quantity)
        {
            return Conflict("Insufficient stock.");
        }

        product.Stock -= request.Quantity;
        product.Version++;

        var order = new Order
        {
            ProductId = product.Id,
            Quantity = request.Quantity,
            TotalAmount = product.Price * request.Quantity,
            OrderDate = DateTime.UtcNow
        };

        _context.Orders.Add(order);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new
            {
                Message = "Stock changed by another order. Please try again."
            });
        }

        return Ok(new
        {
            Message = "Order placed successfully",
            OrderId = order.Id,
            Product = product.Name,
            Quantity = order.Quantity,
            TotalAmount = order.TotalAmount,
            RemainingStock = product.Stock,
            Version = product.Version
        });
    }
}

public class OrderRequest
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }
}

