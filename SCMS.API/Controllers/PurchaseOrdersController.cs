using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/purchase-orders")]
[Authorize(Roles = "Administrator,Manager,Inventory Staff")]
public class PurchaseOrdersController : ControllerBase
{
    private readonly AppDbContext _db;
    public PurchaseOrdersController(AppDbContext db) { _db = db; }
    private Guid UserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private static string NewOrderNumber() => $"PO-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..4]}";
    private static string NewReceiptNumber() => $"PR-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..4]}";

    private async Task<PurchaseOrder?> Load(Guid id) => await _db.PurchaseOrders
        .Include(p => p.Supplier).Include(p => p.CreatedByUser)
        .Include(p => p.Items).ThenInclude(i => i.Product)
        .Include(p => p.Receipts).ThenInclude(r => r.ReceivedByUser)
        .Include(p => p.Receipts).ThenInclude(r => r.Items)
        .FirstOrDefaultAsync(p => p.PurchaseOrderId == id);

    private object Shape(PurchaseOrder p) => new
    {
        purchaseOrderId = p.PurchaseOrderId,
        orderNumber = p.OrderNumber,
        supplierId = p.SupplierId,
        supplierName = p.Supplier?.SupplierName,
        createdBy = p.CreatedBy,
        createdByName = p.CreatedByUser?.FullName,
        orderStatus = p.OrderStatus,
        orderDate = p.OrderDate,
        expectedDate = p.ExpectedDate,
        notes = p.Notes,
        createdAt = p.CreatedAt,
        items = p.Items.Select(i => new
        {
            purchaseOrderItemId = i.PurchaseOrderItemId,
            productId = i.ProductId,
            productName = i.Product?.ProductName,
            quantityOrdered = i.QuantityOrdered,
            quantityReceived = i.ReceiptItems.Sum(ri => ri.QuantityReceived),
            unitCost = i.UnitCost,
            lineTotal = i.LineTotal,
            createdAt = i.CreatedAt
        }),
        receipts = p.Receipts.Select(r => new
        {
            purchaseReceiptId = r.PurchaseReceiptId,
            receiptNumber = r.ReceiptNumber,
            receivedBy = r.ReceivedBy,
            receivedByName = r.ReceivedByUser?.FullName,
            receivedAt = r.ReceivedAt,
            notes = r.Notes,
            items = r.Items.Select(ri => new { purchaseReceiptItemId = ri.PurchaseReceiptItemId, purchaseOrderItemId = ri.PurchaseOrderItemId, quantityReceived = ri.QuantityReceived, unitCost = ri.UnitCost })
        })
    };

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? status, [FromQuery] Guid? supplierId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.PurchaseOrders.AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(p => p.OrderStatus == status);
        if (supplierId.HasValue) q = q.Where(p => p.SupplierId == supplierId.Value);
        var total = await q.CountAsync();
        var ids = await q.OrderByDescending(p => p.CreatedAt).Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(p => p.PurchaseOrderId).ToListAsync();
        var list = new List<PurchaseOrder>();
        foreach (var id in ids) list.Add((await Load(id))!);
        return Ok(new { items = list.Select(Shape), pageNumber, pageSize, totalCount = total, totalPages = (int)Math.Ceiling(total / (double)pageSize) });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var p = await Load(id);
        if (p == null) return NotFound();
        return Ok(Shape(p));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PoCreateReq req)
    {
        var po = new PurchaseOrder
        {
            SupplierId = req.SupplierId,
            CreatedBy = UserId(),
            OrderNumber = NewOrderNumber(),
            OrderStatus = "Draft",
            ExpectedDate = req.ExpectedDate,
            Notes = req.Notes
        };
        _db.PurchaseOrders.Add(po);
        await _db.SaveChangesAsync();
        foreach (var it in req.Items)
        {
            _db.PurchaseOrderItems.Add(new PurchaseOrderItem
            {
                PurchaseOrderId = po.PurchaseOrderId,
                ProductId = it.ProductId,
                QuantityOrdered = it.QuantityOrdered,
                UnitCost = it.UnitCost,
                LineTotal = it.QuantityOrdered * it.UnitCost
            });
        }
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = po.PurchaseOrderId }, Shape((await Load(po.PurchaseOrderId))!));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] PoCreateReq req)
    {
        var po = await _db.PurchaseOrders.FindAsync(id);
        if (po == null) return NotFound();
        if (po.OrderStatus != "Draft") return Conflict();
        po.SupplierId = req.SupplierId;
        po.ExpectedDate = req.ExpectedDate;
        po.Notes = req.Notes;
        // replace items
        var old = await _db.PurchaseOrderItems.Where(i => i.PurchaseOrderId == id).ToListAsync();
        _db.PurchaseOrderItems.RemoveRange(old);
        await _db.SaveChangesAsync();
        foreach (var it in req.Items)
        {
            _db.PurchaseOrderItems.Add(new PurchaseOrderItem
            {
                PurchaseOrderId = id,
                ProductId = it.ProductId,
                QuantityOrdered = it.QuantityOrdered,
                UnitCost = it.UnitCost,
                LineTotal = it.QuantityOrdered * it.UnitCost
            });
        }
        await _db.SaveChangesAsync();
        return Ok(Shape((await Load(id))!));
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var po = await _db.PurchaseOrders.FindAsync(id);
        if (po == null) return NotFound();
        if (po.OrderStatus == "Cancelled") return Conflict(new { message = "Already cancelled." });
        if (po.OrderStatus == "Received") return Conflict(new { message = "Received orders cannot be cancelled." });
        po.OrderStatus = "Cancelled";
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:guid}/receipts")]
    public async Task<IActionResult> Receive(Guid id, [FromBody] ReceiptReq req)
    {
        var po = await Load(id);
        if (po == null) return NotFound();
        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var receipt = new PurchaseReceipt { PurchaseOrderId = id, ReceivedBy = UserId(), ReceiptNumber = NewReceiptNumber(), Notes = req.Notes };
            _db.PurchaseReceipts.Add(receipt);
            await _db.SaveChangesAsync();
            foreach (var it in req.Items)
            {
                var poi = await _db.PurchaseOrderItems.FindAsync(it.PurchaseOrderItemId);
                if (poi == null) continue;
                _db.PurchaseReceiptItems.Add(new PurchaseReceiptItem { PurchaseReceiptId = receipt.PurchaseReceiptId, PurchaseOrderItemId = it.PurchaseOrderItemId, QuantityReceived = it.QuantityReceived, UnitCost = it.UnitCost });
                // stock movement positive
                _db.StockMovements.Add(new StockMovement { ProductId = poi.ProductId, MovementType = "Purchase", QuantityChange = it.QuantityReceived, ReferenceType = "PurchaseReceipt", ReferenceId = receipt.PurchaseReceiptId, RecordedBy = UserId(), Reason = "Purchase received" });
            }
            // update status
            var allItems = await _db.PurchaseOrderItems.Where(i => i.PurchaseOrderId == id).ToListAsync();
            var receivedMap = (await _db.PurchaseReceiptItems.Where(ri => ri.PurchaseReceipt!.PurchaseOrderId == id).ToListAsync())
                .GroupBy(ri => ri.PurchaseOrderItemId).ToDictionary(g => g.Key, g => g.Sum(x => x.QuantityReceived));
            bool allReceived = allItems.All(i => receivedMap.GetValueOrDefault(i.PurchaseOrderItemId) >= i.QuantityOrdered);
            bool anyReceived = receivedMap.Values.Any(v => v > 0);
            po.OrderStatus = allReceived ? "Received" : (anyReceived ? "PartiallyReceived" : po.OrderStatus);
            if (po.OrderStatus == "Draft") po.OrderStatus = "Ordered";
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            var loaded = await _db.PurchaseReceipts.Include(r => r.ReceivedByUser).Include(r => r.Items).FirstAsync(r => r.PurchaseReceiptId == receipt.PurchaseReceiptId);
            return StatusCode(201, new
            {
                purchaseReceiptId = loaded.PurchaseReceiptId,
                receiptNumber = loaded.ReceiptNumber,
                receivedBy = loaded.ReceivedBy,
                receivedByName = loaded.ReceivedByUser?.FullName,
                receivedAt = loaded.ReceivedAt,
                notes = loaded.Notes,
                items = loaded.Items.Select(ri => new { purchaseReceiptItemId = ri.PurchaseReceiptItemId, purchaseOrderItemId = ri.PurchaseOrderItemId, quantityReceived = ri.QuantityReceived, unitCost = ri.UnitCost })
            });
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }
}

public record PoCreateReq(Guid SupplierId, DateOnly? ExpectedDate, string? Notes, List<PoItemInput> Items);
public record PoItemInput(Guid ProductId, int QuantityOrdered, decimal UnitCost);
public record ReceiptReq(string? Notes, List<ReceiptItemInput> Items);
public record ReceiptItemInput(Guid PurchaseOrderItemId, int QuantityReceived, decimal UnitCost);
