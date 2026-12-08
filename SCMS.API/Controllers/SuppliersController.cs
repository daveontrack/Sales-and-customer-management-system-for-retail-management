using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/suppliers")]
[Authorize(Roles = "Administrator,Manager,Inventory Staff")]
public class SuppliersController : ControllerBase
{
    private readonly AppDbContext _db;
    public SuppliersController(AppDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search, [FromQuery] bool? isActive)
    {
        var q = _db.Suppliers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(s => s.SupplierName.Contains(search));
        if (isActive.HasValue) q = q.Where(s => s.IsActive == isActive.Value);
        return Ok(await q.OrderBy(s => s.SupplierName).Select(s => new { supplierId = s.SupplierId, supplierName = s.SupplierName, contactPerson = s.ContactPerson, phone = s.Phone, email = s.Email, address = s.Address, isActive = s.IsActive, createdAt = s.CreatedAt }).ToListAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var s = await _db.Suppliers.FindAsync(id);
        if (s == null) return NotFound();
        return Ok(new { supplierId = s.SupplierId, supplierName = s.SupplierName, contactPerson = s.ContactPerson, phone = s.Phone, email = s.Email, address = s.Address, isActive = s.IsActive, createdAt = s.CreatedAt });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SupplierReq req)
    {
        var s = new Supplier { SupplierName = req.SupplierName, ContactPerson = req.ContactPerson, Phone = req.Phone, Email = req.Email, Address = req.Address, IsActive = req.IsActive ?? true };
        _db.Suppliers.Add(s);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = s.SupplierId }, new { supplierId = s.SupplierId, supplierName = s.SupplierName, contactPerson = s.ContactPerson, phone = s.Phone, email = s.Email, address = s.Address, isActive = s.IsActive, createdAt = s.CreatedAt });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] SupplierReq req)
    {
        var s = await _db.Suppliers.FindAsync(id);
        if (s == null) return NotFound();
        if (req.SupplierName != null) s.SupplierName = req.SupplierName;
        if (req.ContactPerson != null) s.ContactPerson = req.ContactPerson;
        if (req.Phone != null) s.Phone = req.Phone;
        if (req.Email != null) s.Email = req.Email;
        if (req.Address != null) s.Address = req.Address;
        if (req.IsActive.HasValue) s.IsActive = req.IsActive.Value;
        await _db.SaveChangesAsync();
        return Ok(new { supplierId = s.SupplierId, supplierName = s.SupplierName, contactPerson = s.ContactPerson, phone = s.Phone, email = s.Email, address = s.Address, isActive = s.IsActive, createdAt = s.CreatedAt });
    }
}

public record SupplierReq(string? SupplierName, string? ContactPerson, string? Phone, string? Email, string? Address, bool? IsActive);
