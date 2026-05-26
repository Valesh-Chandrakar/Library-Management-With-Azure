using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LibraryFunctionApp;

public class DashboardStatsHttp
{

	private readonly ILogger<DashboardStatsHttp> _logger;
    private readonly LibraryDbContext _db;
	public DashboardStatsHttp(LibraryDbContext db, ILogger<DashboardStatsHttp> logger)
	{
		_db = db;
		_logger = logger;
	}

	
	[Function("DashboardStatsHttp")]
	public async Task<HttpResponseData> Run(
		[HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Stats")] HttpRequestData req)
	{
		
		var response = req.CreateResponse();

		try
		{
			
			int totalMembers = await _db.Members.CountAsync();

		
			int totalBooks = await _db.Books.CountAsync();


			int activeLoans = await _db.Loans.CountAsync();

			//  response in JSON format
			await response.WriteAsJsonAsync(new
			{
				TotalMembers = totalMembers, 
				TotalBooks = totalBooks,     
				ActiveLoans = activeLoans,    
				Timestamp = DateTime.Now     
			});

			
			return response;
		}
		catch (Exception ex)
		{
			
			_logger.LogError(ex, "Dashboard error");

			
			response.StatusCode = HttpStatusCode.InternalServerError;

			
			await response.WriteStringAsync($"Error: {ex.Message}");

			return response;
		}
	}
}

