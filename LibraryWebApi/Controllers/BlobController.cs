using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using LibraryFunctionApp;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/Blob")]
public class BlobController : ControllerBase
{
	private const string ContainerName = "bookcovers";

	
	private BlobContainerClient GetContainer()
	{
		string connStr = KeyVaultHelper.GetSecret("StorageConnectionString");
		var service = new BlobServiceClient(connStr);
		return service.GetBlobContainerClient(ContainerName);
	}

	
	
	[HttpPost("upload/{bookId}")]
	public async Task<IActionResult> UploadCover(int bookId, IFormFile file)
	{
		try
		{
			if (file == null || file.Length == 0)
				return BadRequest("File is required");

			var container = GetContainer();

			
			await container.CreateIfNotExistsAsync(PublicAccessType.Blob);

			
		var blob = container.GetBlobClient(bookId.ToString());

			using var stream = file.OpenReadStream();
			await blob.UploadAsync(stream, new BlobHttpHeaders
			{
				ContentType = file.ContentType 
			});

			return Ok(new
			{
				BookId = bookId,
				Url = blob.Uri.ToString(), 
				Message = "Cover uploaded successfully"
			});
		}
		catch (Exception ex) { return StatusCode(500, $"Error: {ex.Message}"); }
	}

	

	[HttpGet("{bookId}")]
	public async Task<IActionResult> GetCoverUrl(int bookId)
	{
		try
		{
			var blob = GetContainer().GetBlobClient(bookId.ToString());

			if (!await blob.ExistsAsync())
				return NotFound("Cover not found for this book");

			return Ok(new { BookId = bookId, Url = blob.Uri.ToString() });
		}
		catch (Exception ex) { return StatusCode(500, $"Error: {ex.Message}"); }
	}

	
	[HttpDelete("{bookId}")]
	public async Task<IActionResult> DeleteCover(int bookId)
	{
		try
		{
			var blob = GetContainer().GetBlobClient(bookId.ToString());

			if (await blob.DeleteIfExistsAsync())
				return Ok("Cover deleted successfully");

			return NotFound("Cover not found");
		}
		catch (Exception ex) { return StatusCode(500, $"Error: {ex.Message}"); }
	}
}