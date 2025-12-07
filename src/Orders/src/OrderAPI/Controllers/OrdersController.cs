using Microsoft.AspNetCore.Mvc;
using OrderWebAPI.Services;
using OrderWebAPI.Entities;

namespace OrderWebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class OrdersController(
    OrderService orderService, 
    ILogger<OrdersController> logger) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] Order order)
    {        
        await orderService.CreateAsync(order);

        logger.LogInformation("Ordem criada com sucesso");

        return Created();
    }
}
