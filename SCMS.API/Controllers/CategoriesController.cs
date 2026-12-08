using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/categories")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _db;
    public CategoriesController(AppDbContext db) { _db = db; }

    private bool CanWrite() => User.IsInRole("Administrator") || User.IsInRole("Manager") || User.IsInRole("Inventory Staff");

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search, [FromQuery] bool? isActive)
    {
        var q = _db.Categories.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(c => c.CategoryName.Contains(search));
        if (isActive.HasValue) q = q.Where(c => c.IsActive == isActive.Value);
        return Ok(await q.OrderBy(c => c.CategoryName).Select(c => new { categoryId = c.CategoryId, categoryName = c.CategoryName, description = c.Description, isActive = c.IsActive, createdAt = c.CreatedAt }).ToListAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var c = await _db.Categories.FindAsync(id);
        if (c == null) return NotFound();
        return Ok(new { categoryId = c.CategoryId, categoryName = c.CategoryName, description = c.Description, isActive = c.IsActive, createdAt = c.CreatedAt });
    }

    [HttpPost]
    [Authorize(Roles = "Administrator,Manager,Inventory Staff")]
    public async Task<IActionResult> Create([FromBody] CategoryReq req)
    {
        if (await _db.Categories.AnyAsync(c => c.CategoryName == req.CategoryName)) return Conflict(new { message = "Category name already in use." });
        var c = new Category { CategoryName = req.CategoryName, Description = req.Description, IsActive = req.IsActive ?? true };
        _db.Categories.Add(c);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = c.CategoryId }, new { categoryId = c.CategoryId, categoryName = c.CategoryName, description = c.Description, isActive = c.IsActive, createdAt = c.CreatedAt });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrator,Manager,Inventory Staff")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CategoryReq req)
    {
        var c = await _db.Categories.FindAsync(id);
        if (c == null) return NotFound();
        if (req.CategoryName != null && req.CategoryName != c.CategoryName && await _db.Categories.AnyAsync(x => x.CategoryName == req.CategoryName && x.CategoryId != id)) return Conflict();
        if (req.CategoryName != null) c.CategoryName = req.CategoryName;
        if (req.Description != null) c.Description = req.Description;
        if (req.IsActive.HasValue) c.IsActive = req.IsActive.Value;
        await _db.SaveChangesAsync();
        return Ok(new { categoryId = c.CategoryId, categoryName = c.CategoryName, description = c.Description, isActive = c.IsActive, createdAt = c.CreatedAt });
    }
}

public record CategoryReq(string? CategoryName, string? Description, bool? IsActive);
