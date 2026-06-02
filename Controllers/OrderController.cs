using E_CommerceSystem_API.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Metrics;
using System.Linq;

namespace E_CommerceSystem_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase 
    {
        ApplicationDbContext context = new ApplicationDbContext();

        [HttpPost("PlaceNewOrder")]
        public IActionResult PlaceNewOrder(Order order)
        {
            context.Orders.Add(order);
            context.SaveChanges();
            return Ok("Order added successfully"+ order.O_Id);
        }

        [HttpGet("GetAllOrdersForUser")]
        public IActionResult GetAllOrdersForUser(int UserId)
        {
            var order = context.Orders.Where(o => o.U_Id == UserId).ToList();
            if (order != null)
            {
                return Ok(order);
            }
            return NotFound("User not found");
        }

        [HttpGet("GetOrderDetailsById")]
        public IActionResult GetOrderDetailsById(int id)
        {
            var order = context.Orders.Find(id);
            if (order != null)
            {
                return Ok(order);
            }
            return NotFound("Order not found"); 

        }

    }
}
