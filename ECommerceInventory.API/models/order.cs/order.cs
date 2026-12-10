
using System.ComponentModel.DataAnnotations;

namespace ECommerceInventory.Models;

public class Order
{
    [Key]
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime OrderDate { get; set; }
        = DateTime.UtcNow;
}
