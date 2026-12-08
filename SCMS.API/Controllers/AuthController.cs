using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using SCMS.API.Data;
using SCMS.API.Services;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;
    private readonly AppDbContext _db;
    public AuthController(AuthService auth, AppDbContext db) { _auth = auth; _db = db; }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest(new { message = "Username and password are required." });
        var result = await _auth.LoginAsync(req.Username, req.Password);
        if (result == null) return Unauthorized(new { message = "Invalid credentials." });
        var (token, user) = result.Value;
        return Ok(new
        {
            accessToken = token,
            user = new
            {
                userId = user.UserId,
                username = user.Username,
                fullName = user.FullName,
                role = user.Role?.RoleName
            }
        });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);
        var u = await _db.Users.Include(x => x.Role).FirstOrDefaultAsync(x => x.UserId == userId);
        if (u == null) return NotFound(new { message = "User not found." });
        return Ok(new
        {
            employeeId = u.UserId,
            username = u.Username,
            fullName = u.FullName,
            roleId = u.RoleId,
            roleName = u.Role?.RoleName,
            phone = u.Phone,
            email = u.Email,
            isActive = u.IsActive
        });
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.CurrentPassword) || string.IsNullOrWhiteSpace(req.NewPassword) || req.NewPassword.Length < 8)
            return BadRequest(new { message = "Invalid password." });
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);
        var ok = await _auth.ChangePasswordAsync(userId, req.CurrentPassword, req.NewPassword);
        if (!ok) return BadRequest(new { message = "Current password is incorrect." });
        return NoContent();
    }
}

public record LoginRequest(string Username, string Password);
public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
