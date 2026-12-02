using ForestDeptNew.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForestDeptNew.Controllers
{
    [ApiController]
    [Route("api/errors")]
    public class ErrorDashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public ErrorDashboardController(ApplicationDbContext db)
        {
            _db = db;
        }

        // See all errors
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var errors = await _db.ErrorLogs
                .OrderByDescending(e => e.OccurredAt)
                .ToListAsync();
            return Ok(errors);
        }

        // See errors by service — /api/errors/service/OTP
        [HttpGet("service/{service}")]
        public async Task<IActionResult> GetByService(string service)
        {
            var errors = await _db.ErrorLogs
                .Where(e => e.Service == service)
                .OrderByDescending(e => e.OccurredAt)
                .ToListAsync();
            return Ok(errors);
        }

        // See errors by user — /api/errors/user/123
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(string userId)
        {
            var errors = await _db.ErrorLogs
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.OccurredAt)
                .ToListAsync();
            return Ok(errors);
        }

        // See only unresolved errors — /api/errors/unresolved
        [HttpGet("unresolved")]
        public async Task<IActionResult> GetUnresolved()
        {
            var errors = await _db.ErrorLogs
                .Where(e => !e.IsResolved)
                .OrderByDescending(e => e.OccurredAt)
                .ToListAsync();
            return Ok(errors);
        }
    }
}
