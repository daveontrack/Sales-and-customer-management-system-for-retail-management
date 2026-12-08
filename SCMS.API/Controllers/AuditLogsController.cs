using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/audit-logs")]
[Authorize(Roles = "Administrator")]
public class AuditLogsController : ControllerBase
{
    private readonly AppDbContext _db;
    public AuditLogsController(AppDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] Guid? actorUserId, [FromQuery] string? entityName, [FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.AuditLogs.Include(a => a.ActorUser).AsQueryable();
        if (actorUserId.HasValue) q = q.Where(a => a.ActorUserId == actorUserId.Value);
        if (!string.IsNullOrWhiteSpace(entityName)) q = q.Where(a => a.EntityName == entityName);
        if (from.HasValue) q = q.Where(a => a.CreatedAt >= from.Value);
        if (to.HasValue) q = q.Where(a => a.CreatedAt <= to.Value);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(a => a.CreatedAt).Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(a => new { auditLogId = a.AuditLogId, actorUserId = a.ActorUserId, actorName = a.ActorUser != null ? a.ActorUser.FullName : null, action = a.Action, entityName = a.EntityName, entityId = a.EntityId, oldValues = a.OldValues, newValues = a.NewValues, createdAt = a.CreatedAt })
            .ToListAsync();
        return Ok(new { items, pageNumber, pageSize, totalCount = total, totalPages = (int)Math.Ceiling(total / (double)pageSize) });
    }
}
