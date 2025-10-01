using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.DAL.Models.product
{
  
        public class Product
        {
        [Key]
            public int Id { get; set; }

            [Required]
            public string Category { get; set; }

            [Required]
            public string ProductCode { get; set; } 

            [Required]
            public string Name { get; set; }

            public string? ImagePath { get; set; }
        [Precision(18, 2)]
        [Required]
            public decimal Price { get; set; }

            [Required]
            public int MinimumQuantity { get; set; }
        [Precision(18, 2)]
        public decimal? DiscountRate { get; set; }

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        }
    }

