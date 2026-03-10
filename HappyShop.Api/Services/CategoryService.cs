using Microsoft.EntityFrameworkCore;
using HappyShop.Api.Data;
using HappyShop.Api.Models.DTOs;
using HappyShop.Api.Models.Entities;

namespace HappyShop.Api.Services;

public class CategoryService
{
    private readonly AppDbContext _db;
    private readonly MessageService _msg;

    public CategoryService(AppDbContext db, MessageService msg)
    {
        _db = db;
        _msg = msg;
    }

    public async Task<ApiResponse<List<CategoryDto>>> GetTreeAsync()
    {
        var all = await _db.Categories
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        var tree = BuildTree(all, null);
        return ApiResponse<List<CategoryDto>>.Success(tree);
    }

    public async Task<ApiResponse<CategoryDto>> GetByIdAsync(long id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null)
            return ApiResponse<CategoryDto>.Fail(_msg.T("Category not found"));

        return ApiResponse<CategoryDto>.Success(MapToDto(category));
    }

    public async Task<ApiResponse<CategoryDto>> CreateAsync(CreateCategoryRequest request)
    {
        if (request.ParentId.HasValue)
        {
            var parent = await _db.Categories.FindAsync(request.ParentId.Value);
            if (parent == null)
                return ApiResponse<CategoryDto>.Fail(_msg.T("Parent category not found"));
        }

        var category = new Category
        {
            Name = request.Name,
            Description = request.Description,
            ParentId = request.ParentId,
            SortOrder = request.SortOrder,
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        return ApiResponse<CategoryDto>.Success(MapToDto(category));
    }

    public async Task<ApiResponse<CategoryDto>> UpdateAsync(long id, UpdateCategoryRequest request)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null)
            return ApiResponse<CategoryDto>.Fail(_msg.T("Category not found"));

        if (request.Name != null) category.Name = request.Name;
        if (request.Description != null) category.Description = request.Description;
        if (request.ParentId.HasValue) category.ParentId = request.ParentId == 0 ? null : request.ParentId;
        if (request.SortOrder.HasValue) category.SortOrder = request.SortOrder.Value;
        if (request.IsActive.HasValue) category.IsActive = request.IsActive.Value;

        await _db.SaveChangesAsync();
        return ApiResponse<CategoryDto>.Success(MapToDto(category));
    }

    public async Task<ApiResponse<object>> DeleteAsync(long id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null)
            return ApiResponse<object>.Fail(_msg.T("Category not found"));

        var hasProducts = await _db.Products.AnyAsync(p => p.CategoryId == id);
        if (hasProducts)
            return ApiResponse<object>.Fail(_msg.T("Cannot delete category with products"));

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        return ApiResponse<object>.Success(null, _msg.T("Deleted successfully"));
    }

    private List<CategoryDto> BuildTree(List<Category> all, long? parentId)
    {
        return all
            .Where(c => c.ParentId == parentId)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                ParentId = c.ParentId,
                SortOrder = c.SortOrder,
                IsActive = c.IsActive,
                Children = BuildTree(all, c.Id)
            })
            .ToList();
    }

    private static CategoryDto MapToDto(Category c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Description = c.Description,
        ParentId = c.ParentId,
        SortOrder = c.SortOrder,
        IsActive = c.IsActive,
        Children = new List<CategoryDto>()
    };
}
