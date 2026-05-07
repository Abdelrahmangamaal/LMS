using LMS.BLL.Helper;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Models
{
    public class BookDto : BaseEntityDTO
    {
        [Required(ErrorMessage = "book title required")]
        [MinLength(3, ErrorMessage = "Min length 3")]
        public string Title { get; set; }

        [Required(ErrorMessage = "book author required")]
        [MinLength(3, ErrorMessage = "Min length 3")]
        public string Author { get; set; }

        [Required(ErrorMessage = "book Rate required")]
        [Range(1, 5, ErrorMessage = "Rate must be between 1 and 5")]
        public int Rate { get; set; }
        public string? ImageName { get; set; }
        public IFormFile Image { get; set; }
        public bool IsAvailable { get; set; }
        [Required(ErrorMessage = "book category required")]
        public int CategoryId { get; set; }
        public CategoryDTO? Category { get; set; }
    }
}
