using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HappyShop.Api.Models.DTOs;
using HappyShop.Api.Services;

namespace HappyShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly CartService _cartService;

    public CartController(CartService cartService) => _cartService = cartService;

    private long UserId => long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var result = await _cartService.GetCartAsync(UserId);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddCartItemRequest request)
    {
        var result = await _cartService.AddAsync(UserId, request);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateCartItemRequest request)
    {
        var result = await _cartService.UpdateAsync(UserId, id, request);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remove(long id)
    {
        var result = await _cartService.RemoveAsync(UserId, id);
        return Ok(result);
    }

    [HttpDelete]
    public async Task<IActionResult> Clear()
    {
        var result = await _cartService.ClearAsync(UserId);
        return Ok(result);
    }
}
