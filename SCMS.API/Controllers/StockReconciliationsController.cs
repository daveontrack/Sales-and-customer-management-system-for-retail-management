using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/stock-reconciliations")]
[Authorize(Roles = "Administrator,Manager,Inventory Staff")]
public class StockReconciliationsController : ControllerBase
{
    private readonly AppDbContext _db;
    public StockReconciliationsController(AppDbContext db) { _db = db; }
    private Guid UserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? status, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var q = _db.StockReconciliations.Include(r => r.CountedByUser).Include(r => r.Items).ThenInclude(i => i.Product).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(r => r.Status == status);
        if (from.HasValue) q = q.Where(r => r.ReconciliationDate >= DateOnly.FromDateTime(from.Value));
        if (to.HasValue) q = q.Where(r => r.ReconciliationDate <= DateOnly.FromDateTime(to.Value));
        var list = await q.OrderByDescending(r => r.CreatedAt).ToListAsync();
        return Ok(list.Select(Shape));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ReconciliationCreateReq req)
    {
        var rec = new StockReconciliation { CountedBy = UserId(), ReconciliationDate = req.ReconciliationDate, Status = "Draft", Notes = req.Notes };
        _db.StockReconciliations.Add(rec);
        await _db.SaveChangesAsync();
        foreach (var it in req.Items)
        {
            _db.StockReconciliationItems.Add(new StockReconciliationItem { ReconciliationId = rec.ReconciliationId, ProductId = it.ProductId, SystemQuantity = it.SystemQuantity, PhysicalQuantity = it.PhysicalQuantity, DifferenceQuantity = it.PhysicalQuantity - it.SystemQuantity, Notes = it.Notes });
        }
        await _db.SaveChangesAsync();
        var loaded = await _db.StockReconciliations.Include(r => r.CountedByUser).Include(r => r.Items).ThenInclude(i => i.Product).FirstAsync(r => r.ReconciliationId == rec.ReconciliationId);
        return StatusCode(201, Shape(loaded));
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id)
    {
        var rec = await _db.StockReconciliations.Include(r => r.Items).FirstOrDefaultAsync(r => r.ReconciliationId == id);
        if (rec == null) return NotFound();
        if (rec.Status != "Draft") return Conflict();
        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            foreach (var it in rec.Items)
            {
                if (it.DifferenceQuantity != 0)
                {
                    _db.StockMovements.Add(new StockMovement { ProductId = it.ProductId, MovementType = "Reconciliation", QuantityChange = it.DifferenceQuantity, ReferenceType = "StockReconciliation", ReferenceId = rec.ReconciliationId, RecordedBy = UserId(), Reason = "Stock reconciliation" });
                }
            }
            rec.Status = "Completed";
            rec.CompletedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch { await tx.RollbackAsync(); throw; }
        var loaded = await _db.StockReconciliations.Include(r => r.CountedByUser).Include(r => r.Items).ThenInclude(i => i.Product).FirstAsync(r => r.ReconciliationId == id);
        return Ok(Shape(loaded));
    }

    private static object Shape(StockReconciliation r) => new
    {
        reconciliationId = r.ReconciliationId,
        countedBy = r.CountedBy,
        countedByName = r.CountedByUser?.FullName,
        reconciliationDate = r.ReconciliationDate,
        status = r.Status,
        notes = r.Notes,
        createdAt = r.CreatedAt,
        completedAt = r.CompletedAt,
        items = r.Items.Select(i => new { reconciliationItemId = i.ReconciliationItemId, productId = i.ProductId, productName = i.Product?.ProductName, systemQuantity = i.SystemQuantity, physicalQuantity = i.PhysicalQuantity, differenceQuantity = i.DifferenceQuantity, notes = i.Notes })
    };
}

public record ReconciliationCreateReq(DateOnly ReconciliationDate, string? Notes, List<ReconciliationItemInput> Items);
public record ReconciliationItemInput(Guid ProductId, int SystemQuantity, int PhysicalQuantity, string? Notes);
