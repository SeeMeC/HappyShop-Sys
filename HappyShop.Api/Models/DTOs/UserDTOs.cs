using System.ComponentModel.DataAnnotations;

namespace HappyShop.Api.Models.DTOs;

public class UserDto
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Nickname { get; set; }
    public string? Phone { get; set; }
    public string? AvatarUrl { get; set; }
    public string Role { get; set; } = string.Empty;
    public DateTimeOffset? CreatedAt { get; set; }
}

public class UpdateUserRequest
{
    [StringLength(50)]
    public string? Nickname { get; set; }

    [Phone]
    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(500)]
    public string? AvatarUrl { get; set; }
}
