using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.DAL.Entities
{
    [Table("ReservationTransactions")]
    public class ReservationTransaction : BaseEntity
    {
        [Required]
        public DateTime ReservationDate { get; set; }
        [Required]
        public DateTime ExpirationDate { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public Book Book { get; set; }
        public Member Member { get; set; }
    }
}
