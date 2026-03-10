using Microsoft.EntityFrameworkCore;
using HappyShop.Api.Data;
using HappyShop.Api.Models.DTOs;

namespace HappyShop.Api.Services;

public class UserService
{
    private readonly AppDbContext _db;
    private readonly MessageService _msg;

    public UserService(AppDbContext db, MessageService msg)
    {
        _db = db;
        _msg = msg;
    }

    public async Task<ApiResponse<UserDto>> GetProfileAsync(long userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
            return ApiResponse<UserDto>.Fail(_msg.T("User not found"));

        return ApiResponse<UserDto>.Success(AuthService.MapToDto(user));
    }

    public async Task<ApiResponse<UserDto>> UpdateProfileAsync(long userId, UpdateUserRequest request)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
            return ApiResponse<UserDto>.Fail(_msg.T("User not found"));

        if (request.Nickname != null) user.Nickname = request.Nickname;
        if (request.Phone != null) user.Phone = request.Phone;
        if (request.AvatarUrl != null) user.AvatarUrl = request.AvatarUrl;

        await _db.SaveChangesAsync();
        return ApiResponse<UserDto>.Success(AuthService.MapToDto(user));
    }
}
