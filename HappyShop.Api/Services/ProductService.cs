using Microsoft.EntityFrameworkCore;
using HappyShop.Api.Data;
using HappyShop.Api.Models.DTOs;
using HappyShop.Api.Models.Entities;

namespace HappyShop.Api.Services;

public class ProductService
{
    private readonly AppDbContext _db;
    private readonly MessageService _msg;

    public ProductService(AppDbContext db, MessageService msg)
    {
        _db = db;
        _msg = msg;
    }

    public async Task<ApiResponse<PagedResult<ProductDto>>> GetListAsync(ProductQueryRequest query)
    {
        var q = _db.Products
            .Include(p => p.Category)
            .Where(p => p.Status != "deleted")
            .AsQueryable();

        if (query.CategoryId.HasValue)
            q = q.Where(p => p.CategoryId == query.CategoryId.Value);

        if (!string.IsNullOrWhiteSpace(query.Keyword))
            q = q.Where(p => p.Name.Contains(query.Keyword));

        if (query.MinPrice.HasValue)
            q = q.Where(p => p.Price >= query.MinPrice.Value);

        if (query.MaxPrice.HasValue)
            q = q.Where(p => p.Price <= query.MaxPrice.Value);

        if (!string.IsNullOrWhiteSpace(query.Status))
            q = q.Where(p => p.Status == query.Status);

        var total = await q.CountAsync();

        q = query.SortBy?.ToLower() switch
        {
            "price" => query.SortDesc ? q.OrderByDescending(p => p.Price) : q.OrderBy(p => p.Price),
            "sales" => q.OrderByDescending(p => p.SalesCount),
            _ => q.OrderByDescending(p => p.CreatedAt)
        };

        var items = await q
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(p => MapToDto(p))
            .ToListAsync();

        return ApiResponse<PagedResult<ProductDto>>.Success(new PagedResult<ProductDto>
        {
            Items = items,
            Total = total,
            Page = query.Page,
            PageSize = query.PageSize
        });
    }

    public async Task<ApiResponse<ProductDto>> GetByIdAsync(long id)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return ApiResponse<ProductDto>.Fail(_msg.T("Product not found"));

        return ApiResponse<ProductDto>.Success(MapToDto(product));
    }

    public async Task<ApiResponse<ProductDto>> CreateAsync(CreateProductRequest request)
    {
        var category = await _db.Categories.FindAsync(request.CategoryId);
        if (category == null)
            return ApiResponse<ProductDto>.Fail(_msg.T("Category not found"));

        var product = new Product
        {
            CategoryId = request.CategoryId,
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock,
            ImageUrl = request.ImageUrl,
            Images = request.Images ?? new List<string>(),
            Tags = request.Tags ?? new List<string>(),
            Status = "active",
            SalesCount = 0,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        product.Category = category;
        return ApiResponse<ProductDto>.Success(MapToDto(product));
    }

    public async Task<ApiResponse<ProductDto>> UpdateAsync(long id, UpdateProductRequest request)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return ApiResponse<ProductDto>.Fail(_msg.T("Product not found"));

        if (request.CategoryId.HasValue)
        {
            var category = await _db.Categories.FindAsync(request.CategoryId.Value);
            if (category == null)
                return ApiResponse<ProductDto>.Fail(_msg.T("Category not found"));
            product.CategoryId = request.CategoryId.Value;
            product.Category = category;
        }

        if (request.Name != null) product.Name = request.Name;
        if (request.Description != null) product.Description = request.Description;
        if (request.Price.HasValue) product.Price = request.Price.Value;
        if (request.Stock.HasValue) product.Stock = request.Stock.Value;
        if (request.ImageUrl != null) product.ImageUrl = request.ImageUrl;
        if (request.Images != null) product.Images = request.Images;
        if (request.Tags != null) product.Tags = request.Tags;
        if (request.Status != null) product.Status = request.Status;

        await _db.SaveChangesAsync();
        return ApiResponse<ProductDto>.Success(MapToDto(product));
    }

    public async Task<ApiResponse<object>> DeleteAsync(long id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
            return ApiResponse<object>.Fail(_msg.T("Product not found"));

        product.Status = "deleted";
        await _db.SaveChangesAsync();
        return ApiResponse<object>.Success(null, _msg.T("Deleted successfully"));
    }

    private static ProductDto MapToDto(Product p) => new()
    {
        Id = p.Id,
        CategoryId = p.CategoryId,
        CategoryName = p.Category?.Name,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        Stock = p.Stock,
        ImageUrl = p.ImageUrl,
        Images = p.Images,
        Tags = p.Tags,
        Status = p.Status,
        SalesCount = p.SalesCount,
        CreatedAt = p.CreatedAt
    };
}
