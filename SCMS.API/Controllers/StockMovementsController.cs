using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/stock-movements")]
[Authorize(Roles = "Administrator,Manager,Inventory Staff")]
public class StockMovementsController : ControllerBase
{
    private readonly AppDbContext _db;
    public StockMovementsController(AppDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] Guid? productId, [FromQuery] string? movementType, [FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.StockMovements.Include(m => m.Product).Include(m => m.RecordedByUser).AsQueryable();
        if (productId.HasValue) q = q.Where(m => m.ProductId == productId.Value);
        if (!string.IsNullOrWhiteSpace(movementType)) q = q.Where(m => m.MovementType == movementType);
        if (from.HasValue) q = q.Where(m => m.CreatedAt >= from.Value);
        if (to.HasValue) q = q.Where(m => m.CreatedAt <= to.Value);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(m => m.CreatedAt).Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(m => new { stockMovementId = m.StockMovementId, productId = m.ProductId, productName = m.Product!.ProductName, movementType = m.MovementType, quantityChange = m.QuantityChange, referenceType = m.ReferenceType, referenceId = m.ReferenceId, recordedBy = m.RecordedBy, recordedByName = m.RecordedByUser!.FullName, reason = m.Reason, createdAt = m.CreatedAt })
            .ToListAsync();
        return Ok(new { items, pageNumber, pageSize, totalCount = total, totalPages = (int)Math.Ceiling(total / (double)pageSize) });
    }
}
