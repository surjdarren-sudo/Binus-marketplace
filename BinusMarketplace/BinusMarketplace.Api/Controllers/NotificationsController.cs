using Asp.Versioning;
using BinusMarketplace.Api.Data;
using BinusMarketplace.Api.Dtos;
using BinusMarketplace.Api.Models;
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
    private readonly AppDbContext _db;

    public NotificationsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<NotificationListDto>> GetAll()
    {
        var query = _db.Set<Notification>().AsNoTracking()
            .Where(n => n.RecipientId == CurrentUserId);

        var unread = await query.CountAsync(n => !n.IsRead);

        var rows = await query
            .OrderByDescending(n => n.CreatedAt)
            .Take(20)
            .Select(n => new
            {
                n.Id,
                n.ProductId,
                ProductName = n.Product.Name,
                n.MessagePreview,
                n.CreatedAt,
                n.IsRead,
                First = n.Sender.FirstName,
                Last = n.Sender.LastName,
                Photo = n.Sender.PhotoPath
            })
            .ToListAsync();

        return Ok(new NotificationListDto
        {
            UnreadCount = unread,
            Items = rows.Select(r => new NotificationDto
            {
                Id = r.Id,
                ProductId = r.ProductId,
                ProductName = r.ProductName,
                SenderName = FullName(r.First, r.Last),
                SenderPhotoUrl = FileUrl(r.Photo),
                MessagePreview = r.MessagePreview,
                CreatedAt = AsUtc(r.CreatedAt),
                IsRead = r.IsRead
            }).ToList()
        });
    }

    // Menandai semua notifikasi sebagai sudah dibaca (dipanggil saat dropdown dibuka)
    [HttpPost("read")]
    public async Task<IActionResult> MarkAllRead()
    {
        await _db.Set<Notification>()
            .Where(n => n.RecipientId == CurrentUserId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));

        return NoContent();
    }
}
