using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HappyShop.Api.Models.Entities;

[Table("products")]
public class Product
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("category_id")]
    public long CategoryId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("description")]
    public string? Description { get; set; }

    [Column("price", TypeName = "decimal(12,2)")]
    public decimal Price { get; set; }

    [Column("stock")]
    public int Stock { get; set; } = 0;

    [MaxLength(500)]
    [Column("image_url")]
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Stored as JSONB in PostgreSQL. Mapped via column type annotation;
    /// EF Core + Npgsql serialises List&lt;string&gt; to/from JSON automatically.
    /// </summary>
    [Column("images", TypeName = "jsonb")]
    public List<string> Images { get; set; } = new();

    /// <summary>
    /// Stored as VARCHAR(50)[] (text array) in PostgreSQL.
    /// Npgsql EF Core provider maps List&lt;string&gt; to a PostgreSQL text array natively.
    /// </summary>
    [Column("tags")]
    public List<string> Tags { get; set; } = new();

    [Required]
    [MaxLength(20)]
    [Column("status")]
    public string Status { get; set; } = "active";

    [Column("sales_count")]
    public int SalesCount { get; set; } = 0;

    [Column("created_at")]
    public DateTimeOffset? CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTimeOffset? UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey(nameof(CategoryId))]
    public Category Category { get; set; } = null!;

    public List<CartItem> CartItems { get; set; } = new();

    public List<OrderItem> OrderItems { get; set; } = new();
}
