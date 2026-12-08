using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/customers")]
[Authorize(Roles = "Administrator,Manager,Cashier")]
public class CustomersController : ControllerBase
{
    private readonly AppDbContext _db;
    public CustomersController(AppDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search, [FromQuery] bool? isActive, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.Customers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(c => c.FullName.Contains(search) || (c.Phone != null && c.Phone.Contains(search)));
        if (isActive.HasValue) q = q.Where(c => c.IsActive == isActive.Value);
        var total = await q.CountAsync();
        var items = await q.OrderBy(c => c.FullName).Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(c => new { customerId = c.CustomerId, fullName = c.FullName, phone = c.Phone, email = c.Email, address = c.Address, notes = c.Notes, isActive = c.IsActive, createdAt = c.CreatedAt })
            .ToListAsync();
        return Ok(new { items, pageNumber, pageSize, totalCount = total, totalPages = (int)Math.Ceiling(total / (double)pageSize) });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var c = await _db.Customers.FindAsync(id);
        if (c == null) return NotFound();
        return Ok(new { customerId = c.CustomerId, fullName = c.FullName, phone = c.Phone, email = c.Email, address = c.Address, notes = c.Notes, isActive = c.IsActive, createdAt = c.CreatedAt });
    }

    [HttpGet("{id:guid}/sales")]
    public async Task<IActionResult> Sales(Guid id)
    {
        var list = await _db.Sales.Where(s => s.CustomerId == id).OrderByDescending(s => s.CreatedAt)
            .Select(s => new { saleId = s.SaleId, saleNumber = s.SaleNumber, customerId = s.CustomerId, customerName = s.Customer!.FullName, saleStatus = s.SaleStatus, totalAmount = s.TotalAmount, createdAt = s.CreatedAt })
            .ToListAsync();
        return Ok(list);
    }

    [HttpPost]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<IActionResult> Create([FromBody] CustomerReq req)
    {
        if (!string.IsNullOrWhiteSpace(req.Phone) && await _db.Customers.AnyAsync(c => c.Phone == req.Phone)) return Conflict(new { message = "Phone already in use." });
        var c = new Customer { FullName = req.FullName, Phone = req.Phone, Email = req.Email, Address = req.Address, Notes = req.Notes, IsActive = req.IsActive ?? true };
        _db.Customers.Add(c);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = c.CustomerId }, new { customerId = c.CustomerId, fullName = c.FullName, phone = c.Phone, email = c.Email, address = c.Address, notes = c.Notes, isActive = c.IsActive, createdAt = c.CreatedAt });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CustomerReq req)
    {
        var c = await _db.Customers.FindAsync(id);
        if (c == null) return NotFound();
        if (!string.IsNullOrWhiteSpace(req.Phone) && req.Phone != c.Phone && await _db.Customers.AnyAsync(x => x.Phone == req.Phone && x.CustomerId != id)) return Conflict();
        if (req.FullName != null) c.FullName = req.FullName;
        if (req.Phone != null) c.Phone = req.Phone;
        if (req.Email != null) c.Email = req.Email;
        if (req.Address != null) c.Address = req.Address;
        if (req.Notes != null) c.Notes = req.Notes;
        if (req.IsActive.HasValue) c.IsActive = req.IsActive.Value;
        await _db.SaveChangesAsync();
        return Ok(new { customerId = c.CustomerId, fullName = c.FullName, phone = c.Phone, email = c.Email, address = c.Address, notes = c.Notes, isActive = c.IsActive, createdAt = c.CreatedAt });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var c = await _db.Customers.FindAsync(id);
        if (c == null) return NotFound();
        c.IsActive = false;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public record CustomerReq(string? FullName, string? Phone, string? Email, string? Address, string? Notes, bool? IsActive);
