using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Models
{
    public class MemberDTO : BaseEntityDTO
    {
        [MinLength(3, ErrorMessage = "Min lenght 3")]
        [Required(ErrorMessage = "Name required")]
        public string Name { get; set; }
        [MinLength(3, ErrorMessage = "Min lenght 3")]
        [Required(ErrorMessage = "Email required")]
        [EmailAddress(ErrorMessage ="Invalid Email Address")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Please enter a valid Egyptian mobile number (11 digits starting with 01)")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Membership Date is required")]
        public DateTime MembershipDate { get; set; }
    }
}
