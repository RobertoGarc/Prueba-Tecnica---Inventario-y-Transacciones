using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.DTOs;
using ProductService.Models;

namespace ProductService.Services
{
    public class ProductServiceLogic
    {
        private readonly ApplicationDbContext _db;

        public ProductServiceLogic(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<(List<ProductDto>, int)> GetAll(
            string? name,
            string? category,
            int page,
            int pageSize)
        {
            var query = _db.Products.AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(p => p.Name.Contains(name));

            if (!string.IsNullOrEmpty(category))
                query = query.Where(p => p.Category == category);

            var total = await query.CountAsync();

            var data = await query
                .OrderBy(p => p.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Category = p.Category,
                    ImageUrl = p.ImageUrl,
                    Price = p.Price,
                    Stock = p.Stock
                })
                .ToListAsync();

            return (data, total);
        }

        public async Task<ProductDto?> GetById(int id)
        {
            return await _db.Products
                .Where(p => p.Id == id)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Category = p.Category,
                    ImageUrl = p.ImageUrl,
                    Price = p.Price,
                    Stock = p.Stock
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ProductDto> Create(ProductCreateUpdateDto dto)
        {
            var entity = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Category = dto.Category,
                ImageUrl = dto.ImageUrl,
                Price = dto.Price,
                Stock = dto.Stock
            };

            _db.Products.Add(entity);
            await _db.SaveChangesAsync();

            return new ProductDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Category = entity.Category,
                ImageUrl = entity.ImageUrl,
                Price = entity.Price,
                Stock = entity.Stock
            };
        }

        public async Task<bool> Update(int id, ProductCreateUpdateDto dto)
        {
            var entity = await _db.Products.FindAsync(id);
            if (entity == null) return false;

            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.Category = dto.Category;
            entity.ImageUrl = dto.ImageUrl;
            entity.Price = dto.Price;
            entity.Stock = dto.Stock;
            entity.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Delete(int id)
        {
            var entity = await _db.Products.FindAsync(id);
            if (entity == null) return false;

            _db.Products.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
