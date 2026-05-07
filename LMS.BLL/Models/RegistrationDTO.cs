using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Models
{
    public class RegistrationDTO
    {
        [MinLength(3,ErrorMessage ="Min lenght 3")]
        [Required(ErrorMessage ="Full Name required")]
        public string FullName { get; set; }
        [Required(ErrorMessage ="Email required")]
        [EmailAddress(ErrorMessage ="Invalid Email Address")]
        public string Email { get; set; }
        [Required(ErrorMessage = "password required")]
        [MinLength(6, ErrorMessage = "min length 6")]
        public string Password { get; set; }
        [Required(ErrorMessage = "confirm password required")]
        [MinLength(6, ErrorMessage = "min length 6")]
        [Compare("Password",ErrorMessage ="Password mismatching")]
        public string ConfirmPassword { get; set; }
        [Range(typeof(bool), "true", "true", ErrorMessage = "You need to agree before registering")]
        public bool IsAgree { get; set; }


    }
}
