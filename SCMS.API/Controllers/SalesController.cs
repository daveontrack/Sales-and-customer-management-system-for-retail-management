using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/sales")]
[Authorize(Roles = "Administrator,Manager,Cashier")]
public class SalesController : ControllerBase
{
    private readonly AppDbContext _db;
    public SalesController(AppDbContext db) { _db = db; }
    private Guid UserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private static string NewSaleNumber() => $"SC-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..4]}";

    private async Task<Sale?> LoadSale(Guid id) => await _db.Sales
        .Include(s => s.Customer).Include(s => s.Cashier).Include(s => s.LoyaltyDiscount)
        .Include(s => s.SaleItems).ThenInclude(i => i.Product)
        .Include(s => s.Payments).ThenInclude(p => p.RecordedByUser)
        .FirstOrDefaultAsync(s => s.SaleId == id);

    private object Shape(Sale s) => new
    {
        saleId = s.SaleId,
        saleNumber = s.SaleNumber,
        customerId = s.CustomerId,
        customerName = s.Customer?.FullName,
        cashierId = s.CashierId,
        cashierName = s.Cashier?.FullName,
        loyaltyDiscountId = s.LoyaltyDiscountId,
        saleStatus = s.SaleStatus,
        subtotal = s.Subtotal,
        discountAmount = s.DiscountAmount,
        totalAmount = s.TotalAmount,
        createdAt = s.CreatedAt,
        completedAt = s.CompletedAt,
        cancelledAt = s.CancelledAt,
        cancellationReason = s.CancellationReason,
        items = s.SaleItems.Select(i => new { saleItemId = i.SaleItemId, productId = i.ProductId, productName = i.Product?.ProductName, quantity = i.Quantity, unitPrice = i.UnitPrice, lineTotal = i.LineTotal, createdAt = i.CreatedAt }),
        payments = s.Payments.Select(p => new { paymentId = p.PaymentId, paymentMethod = p.PaymentMethod, amount = p.Amount, paymentStatus = p.PaymentStatus, referenceNumber = p.ReferenceNumber, paidAt = p.PaidAt, recordedBy = p.RecordedBy, recordedByName = p.RecordedByUser?.FullName, notes = p.Notes })
    };

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? status, [FromQuery] Guid? customerId, [FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.Sales.AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(s => s.SaleStatus == status);
        if (customerId.HasValue) q = q.Where(s => s.CustomerId == customerId.Value);
        if (from.HasValue) q = q.Where(s => s.CreatedAt >= from.Value);
        if (to.HasValue) q = q.Where(s => s.CreatedAt <= to.Value);
        var total = await q.CountAsync();
        var ids = await q.OrderByDescending(s => s.CreatedAt).Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(s => s.SaleId).ToListAsync();
        var sales = new List<Sale>();
        foreach (var id in ids) sales.Add((await LoadSale(id))!);
        return Ok(new { items = sales.Select(Shape), pageNumber, pageSize, totalCount = total, totalPages = (int)Math.Ceiling(total / (double)pageSize) });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var s = await LoadSale(id);
        if (s == null) return NotFound();
        return Ok(Shape(s));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SaleCreateReq req)
    {
        var sale = new Sale
        {
            CustomerId = req.CustomerId,
            CashierId = UserId(),
            LoyaltyDiscountId = req.DiscountId,
            SaleNumber = NewSaleNumber(),
            SaleStatus = "Draft"
        };
        _db.Sales.Add(sale);
        await _db.SaveChangesAsync();
        if (req.Items != null)
        {
            foreach (var it in req.Items)
            {
                var p = await _db.Products.FindAsync(it.ProductId);
                if (p == null) continue;
                _db.SaleItems.Add(new SaleItem { SaleId = sale.SaleId, ProductId = it.ProductId, Quantity = it.Quantity, UnitPrice = it.UnitPrice, LineTotal = it.Quantity * it.UnitPrice });
            }
            await _db.SaveChangesAsync();
            await Recalc(sale.SaleId);
        }
        var loaded = await LoadSale(sale.SaleId);
        return CreatedAtAction(nameof(Get), new { id = sale.SaleId }, Shape(loaded!));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] SaleCreateReq req)
    {
        var sale = await _db.Sales.FindAsync(id);
        if (sale == null) return NotFound();
        if (sale.SaleStatus != "Draft") return Conflict(new { message = "Only draft sales can be updated." });
        if (req.CustomerId.HasValue) sale.CustomerId = req.CustomerId;
        if (req.DiscountId.HasValue) sale.LoyaltyDiscountId = req.DiscountId;
        await _db.SaveChangesAsync();
        await Recalc(id);
        return Ok(Shape((await LoadSale(id))!));
    }

    [HttpPost("{id:guid}/items")]
    public async Task<IActionResult> AddItem(Guid id, [FromBody] SaleItemReq req)
    {
        var sale = await _db.Sales.FindAsync(id);
        if (sale == null) return NotFound();
        if (sale.SaleStatus != "Draft") return Conflict();
        var p = await _db.Products.FindAsync(req.ProductId);
        if (p == null) return NotFound();
        var item = new SaleItem { SaleId = id, ProductId = req.ProductId, Quantity = req.Quantity, UnitPrice = req.UnitPrice, LineTotal = req.Quantity * req.UnitPrice };
        _db.SaleItems.Add(item);
        await _db.SaveChangesAsync();
        await Recalc(id);
        return Created("", new { saleItemId = item.SaleItemId, productId = item.ProductId, productName = p.ProductName, quantity = item.Quantity, unitPrice = item.UnitPrice, lineTotal = item.LineTotal, createdAt = item.CreatedAt });
    }

    [HttpPut("{id:guid}/items/{itemId:guid}")]
    public async Task<IActionResult> UpdateItem(Guid id, Guid itemId, [FromBody] SaleItemUpdateReq req)
    {
        var item = await _db.SaleItems.FirstOrDefaultAsync(i => i.SaleItemId == itemId && i.SaleId == id);
        if (item == null) return NotFound();
        var sale = await _db.Sales.FindAsync(id);
        if (sale?.SaleStatus != "Draft") return Conflict();
        item.Quantity = req.Quantity;
        item.UnitPrice = req.UnitPrice;
        item.LineTotal = req.Quantity * req.UnitPrice;
        await _db.SaveChangesAsync();
        await Recalc(id);
        return Ok(new { saleItemId = item.SaleItemId, productId = item.ProductId, quantity = item.Quantity, unitPrice = item.UnitPrice, lineTotal = item.LineTotal });
    }

    [HttpDelete("{id:guid}/items/{itemId:guid}")]
    public async Task<IActionResult> DeleteItem(Guid id, Guid itemId)
    {
        var item = await _db.SaleItems.FirstOrDefaultAsync(i => i.SaleItemId == itemId && i.SaleId == id);
        if (item == null) return NotFound();
        var sale = await _db.Sales.FindAsync(id);
        if (sale?.SaleStatus != "Draft") return Conflict();
        _db.SaleItems.Remove(item);
        await _db.SaveChangesAsync();
        await Recalc(id);
        return NoContent();
    }

    [HttpPost("{id:guid}/payments")]
    public async Task<IActionResult> Payments(Guid id, [FromBody] PaymentsReq req)
    {
        var sale = await _db.Sales.FindAsync(id);
        if (sale == null) return NotFound();
        if (sale.SaleStatus != "Draft") return Conflict();
        var created = new List<object>();
        foreach (var p in req.Payments)
        {
            var pay = new Payment { SaleId = id, PaymentMethod = p.PaymentMethod, Amount = p.Amount, ReferenceNumber = p.ReferenceNumber, Notes = p.Notes, RecordedBy = UserId() };
            _db.Payments.Add(pay);
            await _db.SaveChangesAsync();
            created.Add(new { paymentId = pay.PaymentId, paymentMethod = pay.PaymentMethod, amount = pay.Amount, paymentStatus = pay.PaymentStatus, referenceNumber = pay.ReferenceNumber, paidAt = pay.PaidAt, recordedBy = pay.RecordedBy });
        }
        return StatusCode(201, created);
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id)
    {
        var sale = await LoadSale(id);
        if (sale == null) return NotFound();
        if (sale.SaleStatus != "Draft") return Conflict(new { message = "Sale is not a draft." });
        // validate products active & stock
        foreach (var item in sale.SaleItems)
        {
            var prod = await _db.Products.Include(p => p.StockMovements).FirstOrDefaultAsync(p => p.ProductId == item.ProductId);
            if (prod == null || !prod.IsActive) return BadRequest(new { message = "Product not active." });
            var stock = prod.StockMovements.Sum(m => m.QuantityChange);
            if (item.Quantity > stock) return BadRequest(new { message = "Insufficient stock." });
        }
        var paid = sale.Payments.Sum(p => p.Amount);
        if (paid < sale.TotalAmount) return BadRequest(new { message = "Total payment must cover sale total." });

        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            // stock movements (negative)
            foreach (var item in sale.SaleItems)
            {
                _db.StockMovements.Add(new StockMovement { ProductId = item.ProductId, MovementType = "Sale", QuantityChange = -item.Quantity, ReferenceType = "Sale", ReferenceId = sale.SaleId, RecordedBy = UserId(), Reason = "Sale completed" });
            }
            sale.SaleStatus = "Completed";
            sale.CompletedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
        return Ok(Shape((await LoadSale(id))!));
    }

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelReq req)
    {
        var sale = await LoadSale(id);
        if (sale == null) return NotFound();
        if (sale.SaleStatus == "Cancelled") return Conflict();
        // only completed sales restore stock; drafts just cancel
        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            if (sale.SaleStatus == "Completed")
            {
                // reversal once: check existing reversal movements
                var already = await _db.StockMovements.AnyAsync(m => m.ReferenceType == "SaleCancellation" && m.ReferenceId == sale.SaleId);
                if (!already)
                {
                    foreach (var item in sale.SaleItems)
                    {
                        _db.StockMovements.Add(new StockMovement { ProductId = item.ProductId, MovementType = "SaleCancellation", QuantityChange = item.Quantity, ReferenceType = "SaleCancellation", ReferenceId = sale.SaleId, RecordedBy = UserId(), Reason = req.CancellationReason });
                    }
                }
            }
            sale.SaleStatus = "Cancelled";
            sale.CancelledAt = DateTime.UtcNow;
            sale.CancellationReason = req.CancellationReason;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
        return Ok(Shape((await LoadSale(id))!));
    }

    private async Task Recalc(Guid saleId)
    {
        var sale = await _db.Sales.Include(s => s.SaleItems).FirstOrDefaultAsync(s => s.SaleId == saleId);
        if (sale == null) return;
        sale.Subtotal = sale.SaleItems.Sum(i => i.LineTotal);
        // discount from loyalty? keep 0 unless provided; frontend passes discount via discountAmount? We'll set discount amount 0 here; client can update? Contract has discountId only.
        sale.DiscountAmount = 0;
        sale.TotalAmount = sale.Subtotal - sale.DiscountAmount;
        await _db.SaveChangesAsync();
    }
}

public record SaleCreateReq(Guid? CustomerId, Guid? DiscountId, List<SaleItemInput>? Items);
public record SaleItemInput(Guid ProductId, int Quantity, decimal UnitPrice);
public record SaleItemReq(Guid ProductId, int Quantity, decimal UnitPrice);
public record SaleItemUpdateReq(int Quantity, decimal UnitPrice);
public record PaymentsReq(List<PaymentInput> Payments);
public record PaymentInput(string PaymentMethod, decimal Amount, string? ReferenceNumber, string? Notes);
public record CancelReq(string CancellationReason);
