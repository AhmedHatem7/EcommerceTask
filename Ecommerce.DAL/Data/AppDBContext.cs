using Ecommerce.DAL.Models;
using Ecommerce.DAL.Models.product;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Ecommerce.DAL.Data
{
    public class AppDBContext:IdentityDbContext<ApplicationUser>
    {
        public AppDBContext() { }
        public AppDBContext(DbContextOptions<AppDBContext> options):base(options) { }
        public DbSet<Product> Products { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ApplicationUser>().HasData( 
                new ApplicationUser 
                { 
                    Email="Admin@gmail.com",
                    Id="f8abc888",
                    UserName="Admin User",
                    NormalizedEmail = "ADMIN@SITE.COM",
                    CreatedAt = new DateTime(2025, 09, 30, 0, 0, 0, DateTimeKind.Utc),
                    EmailConfirmed = true,
                    PasswordHash = "AQAAAAIAAYagAAAAEIjJh6/LXD2Bg+3MJGc+CmiaE471FJWBEmlTQ/1OhqkFw0NIgG/beU7wkTfmnuQ/sQ==",
                    SecurityStamp = "STATIC-SECURITY-STAMP-001",
                    ConcurrencyStamp = "STATIC-CONCURRENCY-STAMP-001",
                    LockoutEnabled = false
                }
            );
            builder.Entity<Product>()
         .HasIndex(p => p.ProductCode)
            .IsUnique();
        }
    }
}
