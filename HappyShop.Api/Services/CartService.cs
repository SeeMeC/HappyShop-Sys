using Microsoft.EntityFrameworkCore;
using HappyShop.Api.Data;
using HappyShop.Api.Models.DTOs;
using HappyShop.Api.Models.Entities;

namespace HappyShop.Api.Services;

public class CartService
{
    private readonly AppDbContext _db;
    private readonly MessageService _msg;

    public CartService(AppDbContext db, MessageService msg)
    {
        _db = db;
        _msg = msg;
    }

    public async Task<ApiResponse<List<CartItemDto>>> GetCartAsync(long userId)
    {
        var items = await _db.CartItems
            .Include(ci => ci.Product)
            .Where(ci => ci.UserId == userId)
            .OrderByDescending(ci => ci.CreatedAt)
            .Select(ci => new CartItemDto
            {
                Id = ci.Id,
                ProductId = ci.ProductId,
                ProductName = ci.Product.Name,
                ProductImage = ci.Product.ImageUrl,
                Price = ci.Product.Price,
                Stock = ci.Product.Stock,
                Quantity = ci.Quantity
            })
            .ToListAsync();

        return ApiResponse<List<CartItemDto>>.Success(items);
    }

    public async Task<ApiResponse<CartItemDto>> AddAsync(long userId, AddCartItemRequest request)
    {
        var product = await _db.Products.FindAsync(request.ProductId);
        if (product == null || product.Status != "active")
            return ApiResponse<CartItemDto>.Fail(_msg.T("Product not found or not available"));

        var existing = await _db.CartItems
            .FirstOrDefaultAsync(ci => ci.UserId == userId && ci.ProductId == request.ProductId);

        if (existing != null)
        {
            existing.Quantity += request.Quantity;
            await _db.SaveChangesAsync();
        }
        else
        {
            existing = new CartItem
            {
                UserId = userId,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            _db.CartItems.Add(existing);
            await _db.SaveChangesAsync();
        }

        return ApiResponse<CartItemDto>.Success(new CartItemDto
        {
            Id = existing.Id,
            ProductId = product.Id,
            ProductName = product.Name,
            ProductImage = product.ImageUrl,
            Price = product.Price,
            Stock = product.Stock,
            Quantity = existing.Quantity
        });
    }

    public async Task<ApiResponse<object>> UpdateAsync(long userId, long id, UpdateCartItemRequest request)
    {
        var item = await _db.CartItems
            .FirstOrDefaultAsync(ci => ci.Id == id && ci.UserId == userId);

        if (item == null)
            return ApiResponse<object>.Fail(_msg.T("Cart item not found"));

        item.Quantity = request.Quantity;
        await _db.SaveChangesAsync();
        return ApiResponse<object>.Success(null, _msg.T("Updated successfully"));
    }

    public async Task<ApiResponse<object>> RemoveAsync(long userId, long id)
    {
        var item = await _db.CartItems
            .FirstOrDefaultAsync(ci => ci.Id == id && ci.UserId == userId);

        if (item == null)
            return ApiResponse<object>.Fail(_msg.T("Cart item not found"));

        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
        return ApiResponse<object>.Success(null, _msg.T("Removed successfully"));
    }

    public async Task<ApiResponse<object>> ClearAsync(long userId)
    {
        var items = await _db.CartItems.Where(ci => ci.UserId == userId).ToListAsync();
        _db.CartItems.RemoveRange(items);
        await _db.SaveChangesAsync();
        return ApiResponse<object>.Success(null, _msg.T("Cart cleared"));
    }
}
