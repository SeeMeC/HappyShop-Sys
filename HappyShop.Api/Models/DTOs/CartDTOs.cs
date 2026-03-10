using System.ComponentModel.DataAnnotations;

namespace HappyShop.Api.Models.DTOs;

public class CartItemDto
{
    public long Id { get; set; }
    public long ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImage { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int Quantity { get; set; }
}

public class AddCartItemRequest
{
    [Required]
    public long ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
