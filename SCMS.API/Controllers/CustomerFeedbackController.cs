using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Controllers;

[ApiController]
[Route("api/customer-feedback")]
[Authorize(Roles = "Administrator,Manager,Cashier")]
public class CustomerFeedbackController : ControllerBase
{
    private readonly AppDbContext _db;
    public CustomerFeedbackController(AppDbContext db) { _db = db; }
    private Guid UserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] Guid? customerId)
    {
        var q = _db.CustomerFeedbacks.Include(f => f.Customer).Include(f => f.RecordedByUser).AsQueryable();
        if (customerId.HasValue) q = q.Where(f => f.CustomerId == customerId.Value);
        return Ok(await q.OrderByDescending(f => f.CreatedAt).Select(f => new { feedbackId = f.FeedbackId, customerId = f.CustomerId, customerName = f.Customer!.FullName, recordedBy = f.RecordedBy, recordedByName = f.RecordedByUser!.FullName, rating = f.Rating, feedbackText = f.FeedbackText, createdAt = f.CreatedAt }).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] FeedbackReq req)
    {
        var f = new CustomerFeedback { CustomerId = req.CustomerId, RecordedBy = UserId(), Rating = req.Rating, FeedbackText = req.FeedbackText };
        _db.CustomerFeedbacks.Add(f);
        await _db.SaveChangesAsync();
        await _db.Entry(f).Reference(x => x.Customer).LoadAsync();
        await _db.Entry(f).Reference(x => x.RecordedByUser).LoadAsync();
        return StatusCode(201, new { feedbackId = f.FeedbackId, customerId = f.CustomerId, customerName = f.Customer!.FullName, recordedBy = f.RecordedBy, recordedByName = f.RecordedByUser!.FullName, rating = f.Rating, feedbackText = f.FeedbackText, createdAt = f.CreatedAt });
    }
}

public record FeedbackReq(Guid CustomerId, int? Rating, string FeedbackText);
