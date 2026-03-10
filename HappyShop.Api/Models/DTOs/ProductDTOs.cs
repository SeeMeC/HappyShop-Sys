using System.ComponentModel.DataAnnotations;

namespace HappyShop.Api.Models.DTOs;

public class ProductDto
{
    public long Id { get; set; }
    public long CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }
    public List<string> Images { get; set; } = new();
    public List<string> Tags { get; set; } = new();
    public string Status { get; set; } = string.Empty;
    public int SalesCount { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
}

public class CreateProductRequest
{
    [Required]
    public long CategoryId { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    public List<string>? Images { get; set; }

    public List<string>? Tags { get; set; }
}

public class UpdateProductRequest
{
    public long? CategoryId { get; set; }

    [StringLength(200)]
    public string? Name { get; set; }

    public string? Description { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? Price { get; set; }

    [Range(0, int.MaxValue)]
    public int? Stock { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    public List<string>? Images { get; set; }

    public List<string>? Tags { get; set; }

    public string? Status { get; set; }
}

public class ProductQueryRequest
{
    public long? CategoryId { get; set; }
    public string? Keyword { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Status { get; set; }
    public string? SortBy { get; set; }
    public bool SortDesc { get; set; } = false;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
