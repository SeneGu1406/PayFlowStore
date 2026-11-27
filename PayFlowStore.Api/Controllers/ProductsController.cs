
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayFlowStore.Api.Data;
using PayFlowStore.Api.DTOs;
using PayFlowStore.Api.Models;

namespace PayFlowStore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly PayFlowDbContext _context;

        public ProductsController(PayFlowDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            var products = await _context.Products
                .AsNoTracking()
                .Where(p => p.Active)
                .OrderBy(p => p.Id)
                .ToListAsync();

            return Ok(products);
        }

        // GET: api/products/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && p.Active);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Produto não encontrado."
                });
            }

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<Product>> Create(
            [FromBody] CreateProductRequest request)
        {
            if (decimal.Round(request.Price, 2) != request.Price)
            {
                return BadRequest(new
                {
                    message = "O preço deve ter no máximo duas casas decimais."
                });
            }

            var product = new Product
            {
                Name = request.Name.Trim(),
                Description = request.Description?.Trim(),
                Price = request.Price,
                Active = true
            };

            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.Id },
                product
            );
        }
    }
}
