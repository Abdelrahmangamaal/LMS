using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Models
{
    public class ReservationTransactionDTO : BaseEntityDTO
    {
        [Required(ErrorMessage = "Reservation date is required")]
        public DateTime ReservationDate { get; set; }
        [Required(ErrorMessage = "Expiration date is required")]
        public DateTime ExpirationDate { get; set; }
        [Required(ErrorMessage = "Please select a book")]
        public int BookId { get; set; }
        [Required(ErrorMessage = "Please select a member")]
        public int MemberId { get; set; }
        public BookDto? Book { get; set; }
        public MemberDTO? Member { get; set; }
    }
}
