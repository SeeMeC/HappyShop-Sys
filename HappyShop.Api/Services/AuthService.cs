using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using HappyShop.Api.Data;
using HappyShop.Api.Models.DTOs;
using HappyShop.Api.Models.Entities;

namespace HappyShop.Api.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly MessageService _msg;

    public AuthService(AppDbContext db, IConfiguration config, MessageService msg)
    {
        _db = db;
        _config = config;
        _msg = msg;
    }

    public async Task<ApiResponse<LoginResponse>> RegisterAsync(RegisterRequest request)
    {
        if (await _db.Users.AnyAsync(u => u.Username == request.Username))
            return ApiResponse<LoginResponse>.Fail(_msg.T("Username already exists"));

        if (await _db.Users.AnyAsync(u => u.Email == request.Email))
            return ApiResponse<LoginResponse>.Fail(_msg.T("Email already exists"));

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = "user",
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var token = GenerateToken(user);
        return ApiResponse<LoginResponse>.Success(new LoginResponse
        {
            Token = token,
            User = MapToDto(user)
        });
    }

    public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return ApiResponse<LoginResponse>.Fail(_msg.T("Invalid username or password"));

        if (!user.IsActive)
            return ApiResponse<LoginResponse>.Fail(_msg.T("Account is disabled"));

        user.LastLoginAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync();

        var token = GenerateToken(user);
        return ApiResponse<LoginResponse>.Success(new LoginResponse
        {
            Token = token,
            User = MapToDto(user)
        });
    }

    public async Task<ApiResponse<object>> ChangePasswordAsync(long userId, ChangePasswordRequest request)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
            return ApiResponse<object>.Fail(_msg.T("User not found"));

        if (!BCrypt.Net.BCrypt.Verify(request.OldPassword, user.PasswordHash))
            return ApiResponse<object>.Fail(_msg.T("Old password is incorrect"));

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        await _db.SaveChangesAsync();

        return ApiResponse<object>.Success(null, _msg.T("Password changed successfully"));
    }

    private string GenerateToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public static UserDto MapToDto(User user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        Nickname = user.Nickname,
        Phone = user.Phone,
        AvatarUrl = user.AvatarUrl,
        Role = user.Role,
        CreatedAt = user.CreatedAt
    };
}
