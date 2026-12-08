using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/loyalty-discounts")]
[Authorize(Roles = "Administrator,Manager")]
public class LoyaltyDiscountsController : ControllerBase
{
    private readonly AppDbContext _db;
    public LoyaltyDiscountsController(AppDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] Guid? customerId, [FromQuery] bool? isActive)
    {
        var q = _db.LoyaltyDiscounts.Include(d => d.Customer).AsQueryable();
        if (customerId.HasValue) q = q.Where(d => d.CustomerId == customerId.Value);
        if (isActive.HasValue) q = q.Where(d => d.IsActive == isActive.Value);
        return Ok(await q.OrderByDescending(d => d.DiscountId).Select(d => new { discountId = d.DiscountId, customerId = d.CustomerId, customerName = d.Customer != null ? d.Customer.FullName : null, discountName = d.DiscountName, discountType = d.DiscountType, discountValue = d.DiscountValue, minimumPurchase = d.MinimumPurchase, isActive = d.IsActive, validFrom = d.ValidFrom, validUntil = d.ValidUntil }).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] LoyaltyReq req)
    {
        var d = new LoyaltyDiscount { CustomerId = req.CustomerId, DiscountName = req.DiscountName ?? string.Empty, DiscountType = req.DiscountType ?? "Percentage", DiscountValue = req.DiscountValue ?? 0, MinimumPurchase = req.MinimumPurchase ?? 0, IsActive = req.IsActive ?? true, ValidFrom = req.ValidFrom, ValidUntil = req.ValidUntil };
        _db.LoyaltyDiscounts.Add(d);
        await _db.SaveChangesAsync();
        return StatusCode(201, new { discountId = d.DiscountId });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] LoyaltyReq req)
    {
        var d = await _db.LoyaltyDiscounts.FindAsync(id);
        if (d == null) return NotFound();
        if (req.CustomerId.HasValue) d.CustomerId = req.CustomerId;
        if (req.DiscountName != null) d.DiscountName = req.DiscountName;
        if (req.DiscountType != null) d.DiscountType = req.DiscountType;
        if (req.DiscountValue.HasValue) d.DiscountValue = req.DiscountValue.Value;
        if (req.MinimumPurchase.HasValue) d.MinimumPurchase = req.MinimumPurchase.Value;
        if (req.IsActive.HasValue) d.IsActive = req.IsActive.Value;
        if (req.ValidFrom.HasValue) d.ValidFrom = req.ValidFrom;
        if (req.ValidUntil.HasValue) d.ValidUntil = req.ValidUntil;
        await _db.SaveChangesAsync();
        return Ok(new { discountId = d.DiscountId });
    }
}

public record LoyaltyReq(Guid? CustomerId, string? DiscountName, string? DiscountType, decimal? DiscountValue, decimal? MinimumPurchase, bool? IsActive, DateTime? ValidFrom, DateTime? ValidUntil);
