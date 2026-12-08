using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/follow-ups")]
[Authorize(Roles = "Administrator,Manager")]
public class FollowUpsController : ControllerBase
{
    private readonly AppDbContext _db;
    public FollowUpsController(AppDbContext db) { _db = db; }
    private Guid UserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] Guid? customerId, [FromQuery] Guid? assignedTo, [FromQuery] string? status)
    {
        var q = _db.FollowUps.Include(f => f.Customer).Include(f => f.AssignedToUser).Include(f => f.CreatedByUser).AsQueryable();
        if (customerId.HasValue) q = q.Where(f => f.CustomerId == customerId.Value);
        if (assignedTo.HasValue) q = q.Where(f => f.AssignedTo == assignedTo.Value);
        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(f => f.Status == status);
        return Ok(await q.OrderByDescending(f => f.CreatedAt).Select(f => new { followUpId = f.FollowUpId, customerId = f.CustomerId, customerName = f.Customer!.FullName, assignedTo = f.AssignedTo, assignedToName = f.AssignedToUser != null ? f.AssignedToUser.FullName : null, createdBy = f.CreatedBy, createdByName = f.CreatedByUser!.FullName, subject = f.Subject, description = f.Description, dueAt = f.DueAt, status = f.Status, completedAt = f.CompletedAt, createdAt = f.CreatedAt }).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] FollowUpReq req)
    {
        var f = new FollowUp { CustomerId = req.CustomerId, AssignedTo = req.AssignedTo, CreatedBy = UserId(), Subject = req.Subject, Description = req.Description, DueAt = req.DueAt, Status = req.Status ?? "Open" };
        _db.FollowUps.Add(f);
        await _db.SaveChangesAsync();
        await _db.Entry(f).Reference(x => x.Customer).LoadAsync();
        await _db.Entry(f).Reference(x => x.CreatedByUser).LoadAsync();
        if (f.AssignedTo.HasValue) await _db.Entry(f).Reference(x => x.AssignedToUser).LoadAsync();
        return StatusCode(201, new { followUpId = f.FollowUpId, customerId = f.CustomerId, customerName = f.Customer!.FullName, assignedTo = f.AssignedTo, assignedToName = f.AssignedToUser?.FullName, createdBy = f.CreatedBy, createdByName = f.CreatedByUser!.FullName, subject = f.Subject, description = f.Description, dueAt = f.DueAt, status = f.Status, completedAt = f.CompletedAt, createdAt = f.CreatedAt });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] FollowUpReq req)
    {
        var f = await _db.FollowUps.FindAsync(id);
        if (f == null) return NotFound();
        f.CustomerId = req.CustomerId;
        f.AssignedTo = req.AssignedTo;
        f.Subject = req.Subject;
        f.Description = req.Description;
        f.DueAt = req.DueAt;
        if (req.Status != null) f.Status = req.Status;
        await _db.SaveChangesAsync();
        return Ok(new { followUpId = f.FollowUpId });
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> Status(Guid id, [FromBody] FollowUpStatusReq req)
    {
        var f = await _db.FollowUps.FindAsync(id);
        if (f == null) return NotFound();
        f.Status = req.Status;
        if (req.Status == "Completed") f.CompletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public record FollowUpReq(Guid CustomerId, Guid? AssignedTo, string Subject, string? Description, DateTime? DueAt, string? Status);
public record FollowUpStatusReq(string Status);
