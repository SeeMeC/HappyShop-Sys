using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HappyShop.Api.Models.DTOs;
using HappyShop.Api.Services;

namespace HappyShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrderController(OrderService orderService) => _orderService = orderService;

    private long UserId => long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    private bool IsAdmin => User.IsInRole("admin");

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] OrderQueryRequest query)
    {
        var result = await _orderService.GetListAsync(UserId, query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id)
    {
        var result = await _orderService.GetByIdAsync(UserId, id);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
    {
        var result = await _orderService.CreateAsync(UserId, request);
        return Ok(result);
    }

    [HttpPut("{id}/pay")]
    public async Task<IActionResult> Pay(long id)
    {
        var result = await _orderService.UpdateStatusAsync(id, "paid");
        return Ok(result);
    }

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> Cancel(long id)
    {
        var result = await _orderService.UpdateStatusAsync(id, "cancelled");
        return Ok(result);
    }

    [Authorize(Roles = "admin")]
    [HttpGet("all")]
    public async Task<IActionResult> GetAllOrders([FromQuery] OrderQueryRequest query)
    {
        var result = await _orderService.GetAllOrdersAsync(query);
        return Ok(result);
    }

    [Authorize(Roles = "admin")]
    [HttpPut("{id}/ship")]
    public async Task<IActionResult> Ship(long id)
    {
        var result = await _orderService.UpdateStatusAsync(id, "shipping");
        return Ok(result);
    }

    [Authorize(Roles = "admin")]
    [HttpPut("{id}/complete")]
    public async Task<IActionResult> Complete(long id)
    {
        var result = await _orderService.UpdateStatusAsync(id, "completed");
        return Ok(result);
    }

    [Authorize(Roles = "admin")]
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var result = await _orderService.GetStatsAsync();
        return Ok(result);
    }
}
