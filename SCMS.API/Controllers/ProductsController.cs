using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) { _db = db; }

    private static int StockOf(Product p) => p.StockMovements?.Sum(m => m.QuantityChange) ?? 0;

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search, [FromQuery] Guid? categoryId, [FromQuery] bool? isActive, [FromQuery] bool? lowStock, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.Products.Include(p => p.Category).Include(p => p.StockMovements).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(p => p.ProductName.Contains(search) || p.Sku.Contains(search));
        if (categoryId.HasValue) q = q.Where(p => p.CategoryId == categoryId.Value);
        if (isActive.HasValue) q = q.Where(p => p.IsActive == isActive.Value);
        var all = await q.ToListAsync();
        if (lowStock == true) all = all.Where(p => StockOf(p) <= p.ReorderLevel).ToList();
        var total = all.Count;
        var items = all.OrderBy(p => p.ProductName).Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(p => new { productId = p.ProductId, categoryId = p.CategoryId, categoryName = p.Category!.CategoryName, sku = p.Sku, productName = p.ProductName, description = p.Description, costPrice = p.CostPrice, sellingPrice = p.SellingPrice, reorderLevel = p.ReorderLevel, currentStock = StockOf(p), isActive = p.IsActive, createdAt = p.CreatedAt, updatedAt = p.UpdatedAt })
            .ToList();
        return Ok(new { items, pageNumber, pageSize, totalCount = total, totalPages = (int)Math.Ceiling(total / (double)pageSize) });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var p = await _db.Products.Include(x => x.Category).Include(x => x.StockMovements).FirstOrDefaultAsync(x => x.ProductId == id);
        if (p == null) return NotFound();
        return Ok(new { productId = p.ProductId, categoryId = p.CategoryId, categoryName = p.Category!.CategoryName, sku = p.Sku, productName = p.ProductName, description = p.Description, costPrice = p.CostPrice, sellingPrice = p.SellingPrice, reorderLevel = p.ReorderLevel, currentStock = StockOf(p), isActive = p.IsActive, createdAt = p.CreatedAt, updatedAt = p.UpdatedAt });
    }

    [HttpPost]
    [Authorize(Roles = "Administrator,Manager,Inventory Staff")]
    public async Task<IActionResult> Create([FromBody] ProductReq req)
    {
        if (await _db.Products.AnyAsync(p => p.Sku == req.Sku)) return Conflict(new { message = "SKU already in use." });
        var p = new Product { CategoryId = req.CategoryId ?? Guid.Empty, Sku = req.Sku ?? string.Empty, ProductName = req.ProductName ?? string.Empty, Description = req.Description, CostPrice = req.CostPrice ?? 0, SellingPrice = req.SellingPrice ?? 0, ReorderLevel = req.ReorderLevel ?? 0, IsActive = req.IsActive ?? true };
        _db.Products.Add(p);
        await _db.SaveChangesAsync();
        // opening stock
        if (req.OpeningStock.HasValue && req.OpeningStock.Value > 0)
        {
            var userId = GetUserId();
            _db.StockMovements.Add(new StockMovement { ProductId = p.ProductId, MovementType = "Opening", QuantityChange = req.OpeningStock.Value, RecordedBy = userId, Reason = "Opening stock" });
            await _db.SaveChangesAsync();
        }
        await _db.Entry(p).Reference(x => x.Category).LoadAsync();
        p.StockMovements = await _db.StockMovements.Where(m => m.ProductId == p.ProductId).ToListAsync();
        return CreatedAtAction(nameof(Get), new { id = p.ProductId }, new { productId = p.ProductId, categoryId = p.CategoryId, categoryName = p.Category!.CategoryName, sku = p.Sku, productName = p.ProductName, description = p.Description, costPrice = p.CostPrice, sellingPrice = p.SellingPrice, reorderLevel = p.ReorderLevel, currentStock = StockOf(p), isActive = p.IsActive, createdAt = p.CreatedAt, updatedAt = p.UpdatedAt });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrator,Manager,Inventory Staff")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ProductReq req)
    {
        var p = await _db.Products.FindAsync(id);
        if (p == null) return NotFound();
        if (req.Sku != null && req.Sku != p.Sku && await _db.Products.AnyAsync(x => x.Sku == req.Sku && x.ProductId != id)) return Conflict();
        if (req.CategoryId.HasValue) p.CategoryId = req.CategoryId.Value;
        if (req.Sku != null) p.Sku = req.Sku;
        if (req.ProductName != null) p.ProductName = req.ProductName;
        if (req.Description != null) p.Description = req.Description;
        if (req.CostPrice.HasValue) p.CostPrice = req.CostPrice.Value;
        if (req.SellingPrice.HasValue) p.SellingPrice = req.SellingPrice.Value;
        if (req.ReorderLevel.HasValue) p.ReorderLevel = req.ReorderLevel.Value;
        if (req.IsActive.HasValue) p.IsActive = req.IsActive.Value;
        p.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(new { productId = p.ProductId });
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Administrator,Manager,Inventory Staff")]
    public async Task<IActionResult> Status(Guid id, [FromBody] StatusReq req)
    {
        var p = await _db.Products.FindAsync(id);
        if (p == null) return NotFound();
        p.IsActive = req.IsActive;
        p.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
public record ProductReq(Guid? CategoryId, string? Sku, string? ProductName, string? Description, decimal? CostPrice, decimal? SellingPrice, int? ReorderLevel, bool? IsActive, int? OpeningStock);
