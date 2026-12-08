using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/inventory")]
[Authorize(Roles = "Administrator,Manager,Inventory Staff")]
public class InventoryController : ControllerBase
{
    private readonly AppDbContext _db;
    public InventoryController(AppDbContext db) { _db = db; }
    private Guid UserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("stock-levels")]
    public async Task<IActionResult> StockLevels([FromQuery] string? search, [FromQuery] Guid? categoryId, [FromQuery] bool? lowStockOnly)
    {
        var products = await _db.Products.Include(p => p.Category).Include(p => p.StockMovements).ToListAsync();
        var res = products.Select(p =>
        {
            var stock = p.StockMovements.Sum(m => m.QuantityChange);
            return new { productId = p.ProductId, productName = p.ProductName, sku = p.Sku, categoryName = p.Category?.CategoryName, currentStock = stock, reorderLevel = p.ReorderLevel, isLowStock = stock <= p.ReorderLevel };
        });
        if (!string.IsNullOrWhiteSpace(search)) res = res.Where(x => x.productName.Contains(search) || x.sku.Contains(search));
        if (categoryId.HasValue) res = res.Where(x => _db.Products.Any(p => p.ProductId == x.productId && p.CategoryId == categoryId.Value));
        if (lowStockOnly == true) res = res.Where(x => x.isLowStock);
        return Ok(res.OrderBy(x => x.productName).ToList());
    }

    [HttpPost("adjustments")]
    public async Task<IActionResult> Adjust([FromBody] AdjustmentReq req)
    {
        var product = await _db.Products.Include(p => p.StockMovements).FirstOrDefaultAsync(p => p.ProductId == req.ProductId);
        if (product == null) return NotFound();
        var current = product.StockMovements.Sum(m => m.QuantityChange);
        int next = req.Mode == "Reconcile" ? req.Quantity : current + req.Quantity;
        if (next < 0) return BadRequest(new { message = "Resulting stock cannot be negative." });
        var movement = new StockMovement { ProductId = req.ProductId, MovementType = req.Mode == "Reconcile" ? "Reconciliation" : "Adjustment", QuantityChange = req.Mode == "Reconcile" ? (req.Quantity - current) : req.Quantity, ReferenceType = "Adjustment", RecordedBy = UserId(), Reason = req.Reason };
        _db.StockMovements.Add(movement);
        await _db.SaveChangesAsync();
        return StatusCode(201, new { stockMovementId = movement.StockMovementId, productId = movement.ProductId, productName = product.ProductName, movementType = movement.MovementType, quantityChange = movement.QuantityChange, referenceType = movement.ReferenceType, recordedBy = movement.RecordedBy, reason = movement.Reason, createdAt = movement.CreatedAt });
    }
}

public record AdjustmentReq(Guid ProductId, string Mode, int Quantity, string Reason);
