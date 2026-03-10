using Microsoft.EntityFrameworkCore;
using HappyShop.Api.Data;
using HappyShop.Api.Models.DTOs;
using HappyShop.Api.Models.Entities;

namespace HappyShop.Api.Services;

public class OrderService
{
    private readonly AppDbContext _db;
    private readonly MessageService _msg;

    public OrderService(AppDbContext db, MessageService msg)
    {
        _db = db;
        _msg = msg;
    }

    public async Task<ApiResponse<PagedResult<OrderDto>>> GetListAsync(long userId, OrderQueryRequest query)
    {
        var q = _db.Orders
            .Include(o => o.OrderItems)
            .Where(o => o.UserId == userId)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Status))
            q = q.Where(o => o.Status == query.Status);

        var total = await q.CountAsync();

        var items = await q
            .OrderByDescending(o => o.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return ApiResponse<PagedResult<OrderDto>>.Success(new PagedResult<OrderDto>
        {
            Items = items.Select(MapToDto).ToList(),
            Total = total,
            Page = query.Page,
            PageSize = query.PageSize
        });
    }

    public async Task<ApiResponse<PagedResult<OrderDto>>> GetAllOrdersAsync(OrderQueryRequest query)
    {
        var q = _db.Orders
            .Include(o => o.OrderItems)
            .Include(o => o.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Status))
            q = q.Where(o => o.Status == query.Status);

        var total = await q.CountAsync();

        var items = await q
            .OrderByDescending(o => o.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return ApiResponse<PagedResult<OrderDto>>.Success(new PagedResult<OrderDto>
        {
            Items = items.Select(MapToDto).ToList(),
            Total = total,
            Page = query.Page,
            PageSize = query.PageSize
        });
    }

    public async Task<ApiResponse<OrderDto>> GetByIdAsync(long userId, long id)
    {
        var order = await _db.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        if (order == null)
            return ApiResponse<OrderDto>.Fail(_msg.T("Order not found"));

        return ApiResponse<OrderDto>.Success(MapToDto(order));
    }

    public async Task<ApiResponse<OrderDto>> CreateAsync(long userId, CreateOrderRequest request)
    {
        if (request.Items == null || request.Items.Count == 0)
            return ApiResponse<OrderDto>.Fail(_msg.T("Order items cannot be empty"));

        var productIds = request.Items.Select(i => i.ProductId).ToList();
        var products = await _db.Products
            .Where(p => productIds.Contains(p.Id) && p.Status == "active")
            .ToListAsync();

        if (products.Count != request.Items.Count)
            return ApiResponse<OrderDto>.Fail(_msg.T("Some products not found or not available"));

        foreach (var item in request.Items)
        {
            var product = products.First(p => p.Id == item.ProductId);
            if (product.Stock < item.Quantity)
                return ApiResponse<OrderDto>.Fail($"{_msg.T("Product not found")} '{product.Name}' - insufficient stock");
        }

        var orderNo = "HS" + DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmss") + Random.Shared.Next(1000, 9999);

        var orderItems = request.Items.Select(item =>
        {
            var product = products.First(p => p.Id == item.ProductId);
            return new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                ProductImage = product.ImageUrl,
                Price = product.Price,
                Quantity = item.Quantity,
                Subtotal = product.Price * item.Quantity,
                CreatedAt = DateTimeOffset.UtcNow
            };
        }).ToList();

        var order = new Order
        {
            OrderNo = orderNo,
            UserId = userId,
            Status = "pending",
            TotalAmount = orderItems.Sum(i => i.Subtotal),
            ShippingName = request.ShippingName,
            ShippingPhone = request.ShippingPhone,
            ShippingAddress = request.ShippingAddress,
            Remark = request.Remark,
            OrderItems = orderItems,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // Clear purchased items from cart
        var cartItems = await _db.CartItems
            .Where(ci => ci.UserId == userId && productIds.Contains(ci.ProductId))
            .ToListAsync();
        _db.CartItems.RemoveRange(cartItems);
        await _db.SaveChangesAsync();

        return ApiResponse<OrderDto>.Success(MapToDto(order));
    }

    public async Task<ApiResponse<OrderDto>> UpdateStatusAsync(long id, string status)
    {
        var order = await _db.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            return ApiResponse<OrderDto>.Fail(_msg.T("Order not found"));

        var validTransitions = new Dictionary<string, string[]>
        {
            ["pending"] = new[] { "paid", "cancelled" },
            ["paid"] = new[] { "shipping" },
            ["shipping"] = new[] { "completed" },
        };

        if (!validTransitions.ContainsKey(order.Status) ||
            !validTransitions[order.Status].Contains(status))
            return ApiResponse<OrderDto>.Fail($"Cannot change status from '{order.Status}' to '{status}'");

        order.Status = status;
        var now = DateTimeOffset.UtcNow;
        switch (status)
        {
            case "paid": order.PaidAt = now; break;
            case "shipping": order.ShippedAt = now; break;
            case "completed": order.CompletedAt = now; break;
            case "cancelled": order.CancelledAt = now; break;
        }

        await _db.SaveChangesAsync();
        return ApiResponse<OrderDto>.Success(MapToDto(order));
    }

    public async Task<ApiResponse<object>> GetStatsAsync()
    {
        var totalOrders = await _db.Orders.CountAsync();
        var totalRevenue = await _db.Orders
            .Where(o => o.Status == "completed")
            .SumAsync(o => o.TotalAmount);
        var pendingOrders = await _db.Orders.CountAsync(o => o.Status == "pending");
        var todayOrders = await _db.Orders
            .CountAsync(o => o.CreatedAt!.Value.Date == DateTimeOffset.UtcNow.Date);

        return ApiResponse<object>.Success(new
        {
            TotalOrders = totalOrders,
            TotalRevenue = totalRevenue,
            PendingOrders = pendingOrders,
            TodayOrders = todayOrders
        });
    }

    private static OrderDto MapToDto(Order o) => new()
    {
        Id = o.Id,
        OrderNo = o.OrderNo,
        Status = o.Status,
        TotalAmount = o.TotalAmount,
        ShippingName = o.ShippingName,
        ShippingPhone = o.ShippingPhone,
        ShippingAddress = o.ShippingAddress,
        Remark = o.Remark,
        Items = o.OrderItems.Select(i => new OrderItemDto
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductName = i.ProductName,
            ProductImage = i.ProductImage,
            Price = i.Price,
            Quantity = i.Quantity,
            Subtotal = i.Subtotal
        }).ToList(),
        CreatedAt = o.CreatedAt,
        PaidAt = o.PaidAt,
        ShippedAt = o.ShippedAt,
        CompletedAt = o.CompletedAt,
        CancelledAt = o.CancelledAt
    };
}
