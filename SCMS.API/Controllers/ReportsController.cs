using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Administrator,Manager")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ReportsController(AppDbContext db) { _db = db; }

    [HttpGet("daily-sales")]
    public async Task<IActionResult> DailySales([FromQuery] DateOnly date)
    {
        var d = date;
        var sales = await _db.Sales.Where(s => s.SaleStatus == "Completed" && DateOnly.FromDateTime(s.CreatedAt) == d).Include(s => s.Payments).ToListAsync();
        var totalRevenue = sales.Sum(s => s.TotalAmount);
        var totalDiscount = sales.Sum(s => s.DiscountAmount);
        var paymentSummary = sales.SelectMany(s => s.Payments).GroupBy(p => p.PaymentMethod).Select(g => new { paymentMethod = g.Key, amount = g.Sum(x => x.Amount) }).ToList();
        return Ok(new { date = d, totalSales = sales.Count, totalRevenue, totalDiscount, paymentSummary });
    }

    [HttpGet("stock")]
    public async Task<IActionResult> Stock()
    {
        var products = await _db.Products.Include(p => p.Category).Include(p => p.StockMovements).ToListAsync();
        return Ok(products.Select(p => new { productId = p.ProductId, productName = p.ProductName, sku = p.Sku, categoryName = p.Category?.CategoryName, currentStock = p.StockMovements.Sum(m => m.QuantityChange), reorderLevel = p.ReorderLevel, isLowStock = p.StockMovements.Sum(m => m.QuantityChange) <= p.ReorderLevel }));
    }

    [HttpGet("payment-summary")]
    public async Task<IActionResult> PaymentSummary([FromQuery] DateOnly from, [FromQuery] DateOnly to)
    {
        var payments = await _db.Payments.Include(p => p.Sale).Where(p => p.Sale!.SaleStatus == "Completed" && DateOnly.FromDateTime(p.PaidAt) >= from && DateOnly.FromDateTime(p.PaidAt) <= to).ToListAsync();
        var totalCollected = payments.Sum(p => p.Amount);
        var byMethod = payments.GroupBy(p => p.PaymentMethod).Select(g => new { paymentMethod = g.Key, amount = g.Sum(x => x.Amount) }).ToList();
        return Ok(new { from, to, totalCollected, byMethod });
    }
}
