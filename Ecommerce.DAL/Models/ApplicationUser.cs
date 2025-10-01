using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.DAL.Models.Authantication;
using Microsoft.AspNetCore.Identity;
namespace Ecommerce.DAL.Models
{
    public class ApplicationUser: IdentityUser
    {
       
        public DateTime? CreatedAt { set; get; } = DateTime.UtcNow;
        public DateTime? LastLoginTime { set; get; }
      public List<RefreshToken>? refreshTokens { set; get; }
      
    }
}
