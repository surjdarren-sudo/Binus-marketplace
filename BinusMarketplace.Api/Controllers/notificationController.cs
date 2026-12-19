using Asp.Versioning;
using BinusMarketplace.Api.Data;
using BinusMarketplace.Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class NotificationsController : ApiBaseController
{
    private readonly AppDbContext _context;

    public NotificationsController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<NotificationsResponse>> Get()
    {
        var me = CurrentUserId;
        var q = _context.Notifications.AsNoTracking().Where(n => n.RecipientId == me);

        var unread = await q.CountAsync(n => !n.IsRead);

        var rows = await q
            .OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.Id)
            .Take(20)
            .Select(n => new
            {
                n.Id, n.ProductId, n.MessagePreview, n.CreatedAt, n.IsRead,
                n.Sender.FirstName, n.Sender.LastName, n.Sender.PhotoPath
            })
            .ToListAsync();

        return Ok(new NotificationsResponse
        {
            UnreadCount = unread,
            Items = rows.Select(r => new NotificationDto
            {
                Id = r.Id,
                ProductId = r.ProductId,
                SenderName = FullName(r.FirstName, r.LastName),
                SenderPhotoUrl = FileUrl(r.PhotoPath),
                MessagePreview = r.MessagePreview,
                CreatedAt = AsUtc(r.CreatedAt),
                IsRead = r.IsRead
            }).ToList()
        });
    }

    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllRead()
    {
        var me = CurrentUserId;
        await _context.Notifications
            .Where(n => n.RecipientId == me && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        return Ok(new { message = "OK" });
    }
}