using System.ComponentModel.DataAnnotations;

namespace ECommerceInventory.Models;

public class Product
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Stock { get; set; }

    [ConcurrencyCheck]
    public int Version { get; set; }
}

