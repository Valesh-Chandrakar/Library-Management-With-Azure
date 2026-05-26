using Azure.Messaging.ServiceBus;
using LibraryFunctionApp;
using LibraryWebApi;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

[ApiController]
[Route("api/Member")]
public class MemberController : ControllerBase
{


	private readonly LibraryDbContext _db;
	public MemberController(LibraryDbContext db) { _db = db; }

	[HttpGet]
	public async Task<IActionResult> GetMembers()
	{
		try
		{
			var members = await _db.Members.ToListAsync();
			return Ok(members);
		}
		catch (Exception ex) { return StatusCode(500, $"Error: {ex.Message}"); }
	}

	
	[HttpPost]
	public async Task<IActionResult> AddMember(Member member)
	{
		try
		{
			_db.Members.Add(member);
			await _db.SaveChangesAsync(); 

			
			string sbConn = KeyVaultHelper.GetSecret("ServiceBusConnectionString");

			await using var client = new ServiceBusClient(sbConn);
			await using var sender = client.CreateSender("welcomequeue"); // target queue name

			
			
			string messageBody = JsonConvert.SerializeObject(member);//MO-Json
			await sender.SendMessageAsync(new ServiceBusMessage(messageBody));

			return Ok(new { Message = "Member Added Successfully", MemberId = member.MemberId });
		}
		catch (Exception ex) { return StatusCode(500, $"Error: {ex.Message}"); }
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteMember(int id)
	{
		try
		{
			var member = await _db.Members.FindAsync(id);
			if (member == null)
				return NotFound("Member not found");

			_db.Members.Remove(member);
			await _db.SaveChangesAsync();
			return Ok("Member Deleted");
		}
		catch (Exception ex) { return StatusCode(500, $"Error: {ex.Message}"); }
	}

	
	[HttpGet("{id}/records")]
	public async Task<IActionResult> GetMemberRecords(int id)
	{
		try
		{
			var member = await _db.Members.FindAsync(id);
			if (member == null)
				return NotFound("Member not found");

	
			var loans = await _db.Loans
								 .Where(l => l.MemberId == id)
								 .ToListAsync();

			return Ok(new { Member = member, Loans = loans }); // Combined response object
		}
		catch (Exception ex) { return StatusCode(500, $"Error: {ex.Message}"); }
	}
}