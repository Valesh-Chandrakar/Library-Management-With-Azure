


using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LibraryFunctionApp;

public class OverdueBooksTimer
{
    private readonly ILogger<OverdueBooksTimer> _logger;
    private readonly LibraryDbContext _db;

    
    public OverdueBooksTimer(LibraryDbContext db, ILogger<OverdueBooksTimer> logger)
    {
        _db = db;
        _logger = logger;
    }

      [Function(nameof(OverdueBooksTimer))]
    public async Task Run([TimerTrigger("0 */5 * * * *")] TimerInfo timer)
    {
        _logger.LogInformation("=== ⏰ Overdue Books Background Job Started ===");
        _logger.LogInformation("Scan time: {time}", DateTime.Now);

        try
        {
            var today = DateTime.Today;

         
            var overdueLoans = await _db.Loans
                .Where(l => l.DueDate < today)
                .ToListAsync();

			_logger.LogInformation("⚠️  Overdue loans found: {count}", overdueLoans.Count);

			
			foreach (var loan in overdueLoans)
			{
                int daysOverdue = (today - loan.DueDate).Days;

                _logger.LogWarning(
                    "📕 OVERDUE | LoanId: {loanId} | MemberId: {memberId} | " +
                    "BookId: {bookId} | DueDate: {due} | Days overdue: {days}",
                    loan.LoanId,
                    loan.MemberId,
                    loan.BookId,
                    loan.DueDate.ToShortDateString(),
                    daysOverdue
                );
            }

            if (overdueLoans.Count == 0)
            {
                _logger.LogInformation("✅ Good news! No overdue books found.");
            }

            if (timer.ScheduleStatus is not null)
			{
                _logger.LogInformation("Next scheduled scan: {next}",
                    timer.ScheduleStatus.Next);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Overdue books job failed: {msg}", ex.Message);
        }
    }
}
