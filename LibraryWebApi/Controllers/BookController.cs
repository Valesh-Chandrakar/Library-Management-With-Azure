
using LibraryWebApi;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/Book")]
public class BookController : ControllerBase
{
	
	private readonly LibraryDbContext _db;
	public BookController(LibraryDbContext db) { _db = db; }

	
	[HttpGet]
	public async Task<IActionResult> GetBooks()
	{
		try
		{
			var books = await _db.Books.ToListAsync();
			return Ok(books); 
		}
		catch (Exception ex)
		{
			return StatusCode(500, $"Error: {ex.Message}");
		}
	}

	[HttpGet("{id}/availability")]
	public async Task<IActionResult> CheckAvailability(int id)
	{
		try
		{
			var book = await _db.Books.FindAsync(id); 
			if (book == null)
				return NotFound("Book not found"); 

			return Ok(new
			{
				book.BookId,
				book.Title,
				book.Author,
				book.TotalCopies,
				book.AvailableCopies,
				IsAvailable = book.AvailableCopies > 0 
			});
		}
		catch (Exception ex) { return StatusCode(500, $"Error: {ex.Message}"); }
	}

	[HttpPost]
	public async Task<IActionResult> AddBook(Book book)
	{
		try
		{
			
			book.AvailableCopies = book.TotalCopies;

			_db.Books.Add(book);
			await _db.SaveChangesAsync(); 

			return Ok(new { Message = "Book Added", BookId = book.BookId });
		}
		catch (Exception ex) { return StatusCode(500, $"Error: {ex.Message}"); }
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteBook(int id)
	{
		try
		{
			var book = await _db.Books.FindAsync(id);
			if (book == null)
				return NotFound("Book not found");

			_db.Books.Remove(book);
			await _db.SaveChangesAsync(); 
			return Ok("Book Deleted");
		}
		catch (Exception ex) { return StatusCode(500, $"Error: {ex.Message}"); }
	}
}