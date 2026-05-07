using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Models
{
    public class CategoryDTO : BaseEntityDTO
    {
        [StringLength(50 , ErrorMessage ="Max lenght 50")]
        [Required(ErrorMessage ="Category name required")]
        [MinLength(3 , ErrorMessage ="Min length 3")]
        public string Name { get; set; }
        [StringLength(300, ErrorMessage = "max lenght 300")]
        [Required(ErrorMessage = "Category description required")]
        [MinLength(3, ErrorMessage = "Min length 3")]
        public string Description { get; set; }
    }
}
