using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.DAL.Models.Authantication.SignUp
{
    public class Register
    {
        [Required(ErrorMessage = "Please Enter Your Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Please Enter Your Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please Enter Valid Password")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please Enter Password Again")]
        public string ConfirmPassword { get; set; }

    }
}
