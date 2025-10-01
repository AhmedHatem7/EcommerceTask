using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.BLL.Dtos.product
{
    public class ProductDto
    {
       
            public int Id { get; set; }
            public string Category { get; set; }
            public string ProductCode { get; set; }
            public string Name { get; set; }
            public string? ImageUrl { get; set; }
            public decimal Price { get; set; }
            public int MinimumQuantity { get; set; }
            public decimal? DiscountRate { get; set; }
        

       
    }
}
