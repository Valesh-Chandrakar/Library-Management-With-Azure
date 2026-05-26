using LibraryWebApi;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/Loan")]
public class LoanController : ControllerBase
{
	private readonly LibraryDbContext _db;
	public LoanController(LibraryDbContext db) { _db = db; }

	[HttpGet]
	public async Task<IActionResult> GetLoans()
	{
		try
		{
			var loans = await _db.Loans.ToListAsync();
			return Ok(loans);
		}
		catch (Exception ex) { return StatusCode(500, $"Error: {ex.Message}"); }
	}


	[HttpPost]
	public async Task<IActionResult> AddLoan(Loan loan)
	{
		try
		{
			var book = await _db.Books.FindAsync(loan.BookId);

			if (book == null)
				return NotFound("Book not found"); 

			if (book.AvailableCopies <= 0)
				return BadRequest("Book not available - all copies are borrowed"); 

			
			loan.BorrowDate = DateTime.Now;
			loan.DueDate = DateTime.Now.AddDays(14); 

			_db.Loans.Add(loan);

			
			book.AvailableCopies -= 1;

			
			await _db.SaveChangesAsync();

			return Ok(new { Message = "Loan Created Successfully", LoanId = loan.LoanId });
		}
		catch (Exception ex) { return StatusCode(500, $"Error: {ex.Message}"); }
	}

	
	[HttpDelete("{id}")]
	public async Task<IActionResult> ReturnLoan(int id)
	{
		try
		{
			var loan = await _db.Loans.FindAsync(id);
			if (loan == null)
				return NotFound("Loan not found");

			_db.Loans.Remove(loan); 

			var book = await _db.Books.FindAsync(loan.BookId);
			if (book != null)
				book.AvailableCopies += 1; 

			await _db.SaveChangesAsync(); 
			return Ok("Book Returned Successfully");
		}
		catch (Exception ex) { return StatusCode(500, $"Error: {ex.Message}"); }
	}
}