using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace Ecommerce.BLL.Dtos.product
{
    public class CreateProductDto
    {
       

            [Required]
            public string Category { get; set; }

            [Required]
            public string ProductCode { get; set; }

            [Required]
            public string Name { get; set; }

            public string? ImagePath { get; set; }

        [Required]
            public decimal Price { get; set; }

            [Required]
            public int MinimumQuantity { get; set; }

            public decimal? DiscountRate { get; set; }
        }
    }

