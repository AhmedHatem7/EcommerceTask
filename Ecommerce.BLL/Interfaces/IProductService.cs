using Ecommerce.BLL.Dtos.product;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.BLL.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(int id);
        Task<ProductDto> CreateAsync(CreateProductDto dto, IFormFile? imageFile);
        Task<bool> UpdateAsync(int id, CreateProductDto dto, IFormFile? imageFile);
        Task<bool> DeleteAsync(int id);
    }
}
