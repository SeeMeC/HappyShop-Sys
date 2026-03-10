using System.ComponentModel.DataAnnotations;

namespace HappyShop.Api.Models.DTOs;

public class CategoryDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public long? ParentId { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public List<CategoryDto> Children { get; set; } = new();
}

public class CreateCategoryRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public long? ParentId { get; set; }

    public int SortOrder { get; set; } = 0;
}

public class UpdateCategoryRequest
{
    [StringLength(100)]
    public string? Name { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public long? ParentId { get; set; }

    public int? SortOrder { get; set; }

    public bool? IsActive { get; set; }
}
