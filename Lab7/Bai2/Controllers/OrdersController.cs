using Bai2.Data;
using Bai2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bai2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderContext _context;

    public OrdersController(OrderContext context)
    {
        _context = context;
    }

    // GET: api/orders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
    {
        var orders = await _context.Orders
            .Include(o => o.Items)
            .ToListAsync();

        return Ok(orders);
    }

    // POST: api/orders
    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder(Order order)
    {
        if (order.Items == null || order.Items.Count == 0)
        {
            return BadRequest("Đơn hàng phải có ít nhất một sản phẩm.");
        }

        foreach (var item in order.Items)
        {
            if (item.Quantity <= 0)
            {
                return BadRequest($"Số lượng sản phẩm (ProductId: {item.ProductId}) phải lớn hơn 0.");
            }
        }

        order.OrderDate = DateTime.Now;

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOrders), new { id = order.Id }, order);
    }
}
