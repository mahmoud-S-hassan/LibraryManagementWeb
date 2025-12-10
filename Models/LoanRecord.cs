using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementWeb.Models
{
    public class LoanRecord
    {
        [Key]
        public int LoanId { get; set; }

        [ForeignKey("Book")]
        [Required(ErrorMessage = "Book ID is required")]
        public int BookId { get; set; }

        [ForeignKey("Member")]
        [Required(ErrorMessage = "Member ID is required")]
        public int MemberId { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime BorrowDate { get; set; } = DateTime.Now;

        [DataType(DataType.DateTime)]
        public DateTime? ReturnDate { get; set; }

        // Navigation properties
        public Book Book { get; set; }
        public Member Member { get; set; }

        public bool IsReturned() => ReturnDate.HasValue;

        public int DaysBorrowed => IsReturned() 
            ? (int)(ReturnDate.Value - BorrowDate).TotalDays 
            : (int)(DateTime.Now - BorrowDate).TotalDays;

        public bool IsOverdue => !IsReturned() && DateTime.Now > BorrowDate.AddDays(14);

        public int DaysOverdue => IsOverdue 
            ? (int)(DateTime.Now - BorrowDate.AddDays(14)).TotalDays 
            : 0;
    }
}

