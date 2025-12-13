using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public ProductsController(ApplicationDbContext db)
        {
            _db=db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize=20)
        {
            var items = await _db.Products
            .Skip((page-1)*pageSize)
            .Take(pageSize)
            .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _db.Products.FindAsync(id);
            if(item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product p)
        {
            _db.Products.Add(p);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new {id = p.Id}, p);
        }

        [HttpPut("{id}")]  
        public async Task<IActionResult> Update(int id, Product p)
        {
            if(id != p.Id) return BadRequest();
            var exist = await _db.Products.FindAsync(id);
            if(exist == null) return NotFound();
            exist.Name = p.Name;
            exist.Description = p.Description;
            exist.Category = p.Category;
            exist.ImageUrl = p.ImageUrl;
            exist.Price = p.Price;
            exist.Stock = p.Stock;
            exist.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Ok(exist);
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _db.Products.FindAsync(id);
            if(exists == null) return NotFound();
            _db.Products.Remove(exists);
            await _db.SaveChangesAsync();
            return NoContent();
        }     
    }
}