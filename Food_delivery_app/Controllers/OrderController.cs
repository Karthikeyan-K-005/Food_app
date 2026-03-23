using Microsoft.AspNetCore.Mvc;
using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrderController(AppDbContext context)
    {
        _context = context;
    }

    // CUSTOMER PLACES ORDER
    [HttpPost]
    public IActionResult PlaceOrder(Order order)
    {
        order.Status = "Pending";

        _context.Orders.Add(order);
        _context.SaveChanges();

        return Ok(new
        {
            message = "Order placed successfully"
        });
    }

    // STAFF VIEW ALL ORDERS
    [HttpGet]
    public ActionResult<IEnumerable<Order>> GetOrders()
    {
        var orders = _context.Orders.Include(o=>o.Customer).Include(o=>o.Food)
        .Select(o => new
        {
            o.Id,
            o.Quantity,
            o.Status,
            Food=new
            {
                o.Food.Id,
                o.Food.Name,
                o.Food.Price
            },
            Customer = new
            {
                o.Customer.Id,
                o.Customer.Name,
                o.Customer.Email
            }
        })
        .ToList(); 

        return Ok(orders);
    }

    // STAFF UPDATE ORDER STATUS
    [HttpPut("{id}")]
    public IActionResult UpdateOrder(int id, Order updatedOrder)
    {
        var order = _context.Orders.Find(id);

        if (order == null)
            return NotFound(new { message = "Order not found" });

        order.Status = updatedOrder.Status;

        _context.SaveChanges();

        return Ok(new
        {
            message = "Order updated successfully"
        });
    }

    // CUSTOMER VIEW THEIR ORDERS
    [HttpGet("customer/{customerId}")]
    public IActionResult GetCustomerOrders(int customerId)
    {
        var orders = _context.Orders
            .Where(o => o.CustomerId == customerId)
            .Include(o=>o.Food)
            .Select(o => new
            {
                o.Id,
                Food = new
                {
                    o.Food.Id,
                    o.Food.Name,
                    o.Food.Price
                },
                o.Quantity,
                o.Status
            })
            .ToList();

        return Ok(orders);
    }
}