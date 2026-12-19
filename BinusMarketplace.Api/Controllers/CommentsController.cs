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
[Route("api/v{version:apiVersion}/products/{productId:int}/comments")]
[Authorize]
public class CommentsController : ApiBaseController
{
    private const int MaxLength = 500;
    private const int PreviewLength = 100;

    private readonly AppDbContext _db;

    public CommentsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<CommentDto>>> GetAll(int productId)
    {
        var product = await _db.Set<Product>().AsNoTracking().FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null || (product.IsSold && product.SellerId != CurrentUserId))
            return NotFound(new { message = "Produk tidak ditemukan" });

        var rows = await _db.Set<Comment>().AsNoTracking()
            .Where(c => c.ProductId == productId)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new
            {
                c.Id,
                c.UserId,
                c.Text,
                c.CreatedAt,
                First = c.User.FirstName,
                Last = c.User.LastName,
                Photo = c.User.PhotoPath
            })
            .ToListAsync();

        var result = rows.Select(r => new CommentDto
        {
            Id = r.Id,
            UserId = r.UserId,
            UserName = FullName(r.First, r.Last),
            UserPhotoUrl = FileUrl(r.Photo),
            Text = r.Text,
            CreatedAt = AsUtc(r.CreatedAt)
        }).ToList();

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<CommentDto>> Create(int productId, [FromBody] CreateCommentDto dto)
    {
        var text = (dto.Text ?? "").Trim();

        if (text.Length == 0)
            ModelState.AddModelError("text", "Komentar tidak boleh kosong");
        else if (text.Length > MaxLength)
            ModelState.AddModelError("text", "Komentar maksimal 500 karakter");

        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var product = await _db.Set<Product>().AsNoTracking().FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null || (product.IsSold && product.SellerId != CurrentUserId))
            return NotFound(new { message = "Produk tidak ditemukan" });

        var now = DateTime.UtcNow;

        var comment = new Comment
        {
            ProductId = productId,
            UserId = CurrentUserId,
            Text = text,
            CreatedAt = now
        };
        _db.Add(comment);

        // komentar dari orang lain -> penjual dapat notifikasi
        // (komentar penjual sendiri tidak membuat notifikasi)
        if (product.SellerId != CurrentUserId)
        {
            _db.Add(new Notification
            {
                RecipientId = product.SellerId,
                SenderId = CurrentUserId,
                ProductId = productId,
                MessagePreview = text.Length <= PreviewLength ? text : text[..PreviewLength] + "...",
                CreatedAt = now,
                IsRead = false
            });
        }

        // satu SaveChanges = satu transaksi: komentar dan notifikasi tersimpan bersama
        await _db.SaveChangesAsync();

        var user = await _db.Set<AppUser>().AsNoTracking().FirstAsync(u => u.Id == CurrentUserId);

        return Ok(new CommentDto
        {
            Id = comment.Id,
            UserId = user.Id,
            UserName = FullName(user.FirstName, user.LastName),
            UserPhotoUrl = FileUrl(user.PhotoPath),
            Text = comment.Text,
            CreatedAt = AsUtc(comment.CreatedAt)
        });
    }
}
