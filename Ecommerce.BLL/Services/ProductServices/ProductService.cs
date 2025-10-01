using Ecommerce.BLL.Dtos.product;
using Ecommerce.BLL.Interfaces;
using Ecommerce.DAL.Data;
using Ecommerce.DAL.Models.product;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDBContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductService(AppDBContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            return await _context.Products
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Category = p.Category,
                    ProductCode = p.ProductCode,
                    Name = p.Name,
                    ImageUrl = p.ImagePath,
                    Price = p.Price,
                    MinimumQuantity = p.MinimumQuantity,
                    DiscountRate = p.DiscountRate
                }).ToListAsync();
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var p = await _context.Products.FindAsync(id);
            if (p == null) return null;

            return new ProductDto
            {
                Id = p.Id,
                Category = p.Category,
                ProductCode = p.ProductCode,
                Name = p.Name,
                ImageUrl = p.ImagePath,
                Price = p.Price,
                MinimumQuantity = p.MinimumQuantity,
                DiscountRate = p.DiscountRate
            };
        }

        public async Task<ProductDto> CreateAsync(CreateProductDto dto, IFormFile? imageFile)
        {
            try
            {
                string? imagePath = null;

                if (imageFile != null)
                {
                    var folder = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    var fileName = $"{Guid.NewGuid()}_{imageFile.FileName}";
                    var fullPath = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    imagePath = $"/uploads/{fileName}";
                }

                var product = new Product
                {
                    Category = dto.Category,
                    ProductCode = dto.ProductCode,
                    Name = dto.Name,
                    ImagePath = imagePath,
                    Price = dto.Price,
                    MinimumQuantity = dto.MinimumQuantity,
                    DiscountRate = dto.DiscountRate
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return new ProductDto
                {
                    Id = product.Id,
                    Category = product.Category,
                    ProductCode = product.ProductCode,
                    Name = product.Name,
                    ImageUrl = product.ImagePath,
                    Price = product.Price,
                    MinimumQuantity = product.MinimumQuantity,
                    DiscountRate = product.DiscountRate
                };
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException != null && ex.InnerException.Message.Contains("IX_Products_ProductCode"))
                {
                    throw new InvalidOperationException($"Product Code '{dto.ProductCode}' already exists.");
                }

                throw; 
            }
        }

        public async Task<bool> UpdateAsync(int id, CreateProductDto dto, IFormFile? imageFile)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            product.Category = dto.Category;
            product.ProductCode = dto.ProductCode;
            product.Name = dto.Name;
            product.Price = dto.Price;
            product.MinimumQuantity = dto.MinimumQuantity;
            product.DiscountRate = dto.DiscountRate;

            if (imageFile != null)
            {
                var folder = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                var fileName = $"{Guid.NewGuid()}_{imageFile.FileName}";
                var fullPath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                product.ImagePath = $"/uploads/{fileName}";
            }

            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
