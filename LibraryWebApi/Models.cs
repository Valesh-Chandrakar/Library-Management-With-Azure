using System;
using System.ComponentModel.DataAnnotations; 
using Microsoft.EntityFrameworkCore.Metadata.Internal;


namespace LibraryWebApi
{
	public class Member 
	{
		[Key]
		public int MemberId { get; set; }

		[Required(ErrorMessage = "Full name is required")]
		[StringLength(100, MinimumLength = 2, ErrorMessage = "Full name 2-100 characters")]
		public string FullName { get; set; } = string.Empty;

		[Required(ErrorMessage = "Email is required")]
		[EmailAddress(ErrorMessage = "Invalid email format")]
		[StringLength(100)]
		public string Email { get; set; } = string.Empty;

		[Required(ErrorMessage = "Phone is required")]
		[Phone(ErrorMessage = "Invalid phone number")]
		[StringLength(20)]
		public string Phone { get; set; } = string.Empty;
	}

	public class Book
	{
		[Key]
		public int BookId { get; set; }

		[Required(ErrorMessage = "Title is required")]
		[StringLength(200, MinimumLength = 1)]
		public string Title { get; set; } = string.Empty;

		[Required(ErrorMessage = "Author is required")]
		[StringLength(100, MinimumLength = 2)]
		public string Author { get; set; } = string.Empty;

		[Range(1, 1000, ErrorMessage = "Total copies must be between 1 and 1000")]
		public int TotalCopies { get; set; }

		[Range(0, 1000, ErrorMessage = "Available copies must be between 0 and 1000")]
		public int AvailableCopies { get; set; }
	}

	public class Loan
	{
		[Key]
		public int LoanId { get; set; }

		[Range(1, int.MaxValue, ErrorMessage = "Valid MemberId required")]
		public int MemberId { get; set; }

		[Range(1, int.MaxValue, ErrorMessage = "Valid BookId required")]
		public int BookId { get; set; }

		[DataType(DataType.DateTime)]
		public DateTime BorrowDate { get; set; }

		[DataType(DataType.DateTime)]
		public DateTime DueDate { get; set; }
	}
}

