using ForestDeptNew.Models;
using System.Text.Json;

namespace ForestDeptNew.Services
{
    public class ErrorLoggerService
    {
        private readonly ApplicationDbContext _db;

        public ErrorLoggerService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task LogAsync(
            Exception ex,
            string service,
            string userId = "Unknown",
            object extraInfo = null)
        {
            var log = new ErrorLog
            {
                Service = service,
                ErrorType = ex.GetType().FullName,
                Message = ex.Message,
                StackTrace = ex.StackTrace,
                UserId = userId,
                AdditionalInfo = JsonSerializer.Serialize(extraInfo),
                IsResolved = false,
                OccurredAt = DateTime.UtcNow
            };

            _db.ErrorLogs.Add(log);
            await _db.SaveChangesAsync();
        }
    }
}
