using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HappyShop.Api.Models.Entities;

[Table("orders")]
public class Order
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Required]
    [MaxLength(32)]
    [Column("order_no")]
    public string OrderNo { get; set; } = string.Empty;

    [Column("user_id")]
    public long UserId { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("status")]
    public string Status { get; set; } = "pending";

    [Column("total_amount", TypeName = "decimal(12,2)")]
    public decimal TotalAmount { get; set; }

    [MaxLength(100)]
    [Column("shipping_name")]
    public string? ShippingName { get; set; }

    [MaxLength(20)]
    [Column("shipping_phone")]
    public string? ShippingPhone { get; set; }

    [Column("shipping_address")]
    public string? ShippingAddress { get; set; }

    [Column("remark")]
    public string? Remark { get; set; }

    [Column("paid_at")]
    public DateTimeOffset? PaidAt { get; set; }

    [Column("shipped_at")]
    public DateTimeOffset? ShippedAt { get; set; }

    [Column("completed_at")]
    public DateTimeOffset? CompletedAt { get; set; }

    [Column("cancelled_at")]
    public DateTimeOffset? CancelledAt { get; set; }

    [Column("created_at")]
    public DateTimeOffset? CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTimeOffset? UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;

    public List<OrderItem> OrderItems { get; set; } = new();
}
