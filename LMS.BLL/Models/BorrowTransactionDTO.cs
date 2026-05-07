using LMS.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Models
{
    public class BorrowTransactionDTO : BaseEntityDTO
    {
        [Required(ErrorMessage = "Borrow date is required")]
        public DateTime BorrowDate { get; set; }
        [Required(ErrorMessage = "Due date is required")]
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        [Required(ErrorMessage = "Please select a book")]
        public int BookId { get; set; }
        [Required(ErrorMessage = "Please select a member")]
        public int MemberId { get; set; }
        public BookDto? Book { get; set; }
        public MemberDTO? Member { get; set; }
    }
}
