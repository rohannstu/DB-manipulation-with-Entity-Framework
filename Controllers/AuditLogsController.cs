using LibrayAPI.Data;
using LibrayAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrayAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditLogsController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public AuditLogsController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuditLog>>> GetAuditLogs()
    {
        var auditLogs = await _context.AuditLogs
            .OrderByDescending(a => a.OccurredAt)
            .ToListAsync();

        return Ok(auditLogs);
    }
}