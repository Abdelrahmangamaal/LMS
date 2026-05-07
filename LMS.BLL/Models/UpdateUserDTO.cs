using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Models
{
    public class UpdateUserDTO
    {
        public string Id { get; set; }

        [MinLength(3, ErrorMessage = "Min lenght 3")]
        [Required(ErrorMessage = "Full Name required")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Email required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }
    }
}
