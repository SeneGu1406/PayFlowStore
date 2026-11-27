
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayFlowStore.Api.Data;
using PayFlowStore.Api.DTOs;
using PayFlowStore.Api.Models;

namespace PayFlowStore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly PayFlowDbContext _context;

        public OrdersController(PayFlowDbContext context)
        {
            _context = context;
        }

        // GET: api/orders/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderResponse>> GetById(int id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Where(o => o.Id == id)
                .Select(o => new OrderResponse
                {
                    Id = o.Id,
                    ProductId = o.ProductId,
                    ProductName = o.Product.Name,
                    Quantity = o.Quantity,
                    UnitPrice = o.UnitPrice,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return NotFound(new
                {
                    message = "Pedido não encontrado."
                });
            }

            return Ok(order);
        }

        // POST: api/orders
        [HttpPost]
        public async Task<ActionResult<OrderResponse>> Create(
            [FromBody] CreateOrderRequest request)
        {
            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.Id == request.ProductId && p.Active);

            if (product == null)
            {
                return BadRequest(new
                {
                    message = "Produto não encontrado ou indisponível."
                });
            }

            var order = new Order
            {
                CustomerName = request.CustomerName.Trim(),
                CustomerEmail = request.CustomerEmail.Trim(),
                ProductId = product.Id,
                Quantity = request.Quantity,
                UnitPrice = product.Price,
                TotalAmount = product.Price * request.Quantity,
                Status = "PENDING",
                CreatedAt = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            var response = new OrderResponse
            {
                Id = order.Id,
                ProductId = order.ProductId,
                ProductName = product.Name,
                Quantity = order.Quantity,
                UnitPrice = order.UnitPrice,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = order.Id },
                response
            );
        }
    }
}
