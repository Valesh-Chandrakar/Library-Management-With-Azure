

using System.ComponentModel.DataAnnotations;

namespace LibraryFunctionApp
{

    public class Member
    {
        [Key]
        public int MemberId { get; set; }  // auto-increment

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [Phone]
        [StringLength(20)]
        public string Phone { get; set; }
    }



    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Author { get; set; }

        [Range(1, 1000)]
        public int TotalCopies { get; set; }

        [Range(0, 1000)]
        public int AvailableCopies { get; set; }
    }



    public class Loan
    {
        [Key]
        public int LoanId { get; set; }

        [Range(1, int.MaxValue)]
        public int MemberId { get; set; }   

        [Range(1, int.MaxValue)]
        public int BookId { get; set; }     

        [DataType(DataType.DateTime)]
        public DateTime BorrowDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime DueDate { get; set; }
    }
}
