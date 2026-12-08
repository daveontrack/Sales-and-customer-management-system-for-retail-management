using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/employees")]
[Authorize(Roles = "Administrator")]
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _db;
    public EmployeesController(AppDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search, [FromQuery] bool? isActive, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.Users.Include(u => u.Role).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(u => u.Username.Contains(search) || u.FullName.Contains(search));
        if (isActive.HasValue) q = q.Where(u => u.IsActive == isActive.Value);
        var total = await q.CountAsync();
        var items = await q.OrderBy(u => u.FullName).Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(u => new { employeeId = u.UserId, username = u.Username, fullName = u.FullName, roleId = u.RoleId, roleName = u.Role!.RoleName, phone = u.Phone, email = u.Email, isActive = u.IsActive, createdAt = u.CreatedAt, updatedAt = u.UpdatedAt })
            .ToListAsync();
        return Ok(new { items, pageNumber, pageSize, totalCount = total, totalPages = (int)Math.Ceiling(total / (double)pageSize) });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var u = await _db.Users.Include(x => x.Role).FirstOrDefaultAsync(x => x.UserId == id);
        if (u == null) return NotFound();
        return Ok(new { employeeId = u.UserId, username = u.Username, fullName = u.FullName, roleId = u.RoleId, roleName = u.Role!.RoleName, phone = u.Phone, email = u.Email, isActive = u.IsActive, createdAt = u.CreatedAt, updatedAt = u.UpdatedAt });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EmployeeCreateReq req)
    {
        if (await _db.Users.AnyAsync(u => u.Username == req.Username)) return Conflict(new { message = "Username already in use." });
        if (!string.IsNullOrWhiteSpace(req.Phone) && await _db.Users.AnyAsync(u => u.Phone == req.Phone)) return Conflict(new { message = "Phone already in use." });
        if (!string.IsNullOrWhiteSpace(req.Email) && await _db.Users.AnyAsync(u => u.Email == req.Email)) return Conflict(new { message = "Email already in use." });
        var u = new User
        {
            Username = req.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            FullName = req.FullName,
            RoleId = req.RoleId,
            Phone = req.Phone,
            Email = req.Email,
            IsActive = req.IsActive ?? true
        };
        _db.Users.Add(u);
        await _db.SaveChangesAsync();
        await _db.Entry(u).Reference(x => x.Role).LoadAsync();
        return CreatedAtAction(nameof(Get), new { id = u.UserId }, new { employeeId = u.UserId, username = u.Username, fullName = u.FullName, roleId = u.RoleId, roleName = u.Role!.RoleName, phone = u.Phone, email = u.Email, isActive = u.IsActive, createdAt = u.CreatedAt, updatedAt = u.UpdatedAt });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] EmployeeUpdateReq req)
    {
        var u = await _db.Users.FindAsync(id);
        if (u == null) return NotFound();
        if (req.Username != null && req.Username != u.Username && await _db.Users.AnyAsync(x => x.Username == req.Username && x.UserId != id)) return Conflict();
        if (!string.IsNullOrWhiteSpace(req.Phone) && req.Phone != u.Phone && await _db.Users.AnyAsync(x => x.Phone == req.Phone && x.UserId != id)) return Conflict();
        if (!string.IsNullOrWhiteSpace(req.Email) && req.Email != u.Email && await _db.Users.AnyAsync(x => x.Email == req.Email && x.UserId != id)) return Conflict();
        if (req.Username != null) u.Username = req.Username;
        if (req.FullName != null) u.FullName = req.FullName;
        if (req.RoleId.HasValue) u.RoleId = req.RoleId.Value;
        if (req.Phone != null) u.Phone = req.Phone;
        if (req.Email != null) u.Email = req.Email;
        if (req.IsActive.HasValue) u.IsActive = req.IsActive.Value;
        if (!string.IsNullOrWhiteSpace(req.Password)) u.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password);
        u.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _db.Entry(u).Reference(x => x.Role).LoadAsync();
        return Ok(new { employeeId = u.UserId, username = u.Username, fullName = u.FullName, roleId = u.RoleId, roleName = u.Role!.RoleName, phone = u.Phone, email = u.Email, isActive = u.IsActive, createdAt = u.CreatedAt, updatedAt = u.UpdatedAt });
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> Status(Guid id, [FromBody] StatusReq req)
    {
        var u = await _db.Users.FindAsync(id);
        if (u == null) return NotFound();
        u.IsActive = req.IsActive;
        u.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public record EmployeeCreateReq(string Username, string Password, string FullName, Guid RoleId, string? Phone, string? Email, bool? IsActive);
public record EmployeeUpdateReq(string? Username, string? Password, string? FullName, Guid? RoleId, string? Phone, string? Email, bool? IsActive);
public record StatusReq(bool IsActive);
