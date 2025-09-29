using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ChatApp.Data;
using ChatApp.Models;

namespace ChatApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditLogController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuditLogController(AppDbContext context)
        {
            _context = context;
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuditLog>>> GetAllLogs(
            [FromQuery] string? action,
            [FromQuery] string? table)
        {
            var query = _context.AuditLogs.AsQueryable();

            if (!string.IsNullOrEmpty(action))
                query = query.Where(x => x.Action.ToLower() == action.ToLower());

            if (!string.IsNullOrEmpty(table))
                query = query.Where(x => x.TableName.ToLower() == table.ToLower());

            var logs = await query
                .OrderByDescending(x => x.Timestamp)
                .ToListAsync();

            return Ok(logs);
        }
        
        [HttpGet("{id}")]
        public async Task<ActionResult<AuditLog>> GetLogById(int id)
        {
            var log = await _context.AuditLogs.FindAsync(id);

            if (log == null)
                return NotFound();

            return Ok(log);
        }
    }
}