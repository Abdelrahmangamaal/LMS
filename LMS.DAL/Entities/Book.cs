using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.DAL.Entities
{
    [Table("Books")]
    public class Book:BaseEntity
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Author { get; set; }
        [Required]
        public int Rate { get; set; }
        [Required]
        public int CategoryId { get; set; }
        public string? ImageName { get; set; }
        public bool IsAvailable { get; set; } = true;
        public Category Category { get; set; }

    }
}
