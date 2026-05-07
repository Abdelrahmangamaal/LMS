using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.DAL.Entities
{
        [Table("BorrowTransactions")]
        public class BorrowTransaction : BaseEntity
        {
            [Required]
            public DateTime BorrowDate { get; set; }
            [Required]  
            public DateTime DueDate { get; set; }
            public DateTime? ReturnDate { get; set; }
            public int BookId { get; set; }
            public int MemberId { get; set; }
            public Book Book { get; set; }
            public Member Member { get; set; }
        }
}
