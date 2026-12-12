using Microsoft.AspNetCore.Mvc;
using hhWitcher.BusinessLogic.Models;
using hhWitcher.BusinessLogic.Orders;

namespace hhWitcher.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderManager _orderManager;

    public OrdersController(IOrderManager orderManager)
    {
        _orderManager = orderManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders([FromQuery] OrderFilterModel filter)
    {
        var orders = await _orderManager.GetOrdersAsync(filter);
        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(Guid id)
    {
        var order = await _orderManager.GetOrderByIdAsync(id);
        if (order == null)
            return NotFound();
        return Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
        var tempCustomerId = Guid.Parse("11111111-1111-1111-1111-111111111111"); 

        var orderId = await _orderManager.CreateOrderAsync(model, tempCustomerId);
        return CreatedAtAction(nameof(GetOrder), new { id = orderId }, orderId);
    }
}