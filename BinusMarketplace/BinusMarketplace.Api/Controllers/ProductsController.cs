using Asp.Versioning;
using BinusMarketplace.Api.Data;
using BinusMarketplace.Api.Dtos;
using BinusMarketplace.Api.Models;
using BinusMarketplace.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class ProductsController : ApiBaseController
{
    private const int MaxItems = 30;
    private const int MaxPhotos = 10;

    private readonly AppDbContext _db;
    private readonly IFileStorage _files;

    public ProductsController(AppDbContext db, IFileStorage files)
    {
        _db = db;
        _files = files;
    }

    // ---------- DAFTAR ----------

    // Marketplace: produk orang lain yang belum sold
    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductListItemDto>>> GetMarketplace(
        [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 8)
    {
        var query = _db.Products.AsNoTracking()
            .Where(p => !p.IsSold && p.SellerId != CurrentUserId);

        return Ok(await BuildPage(query, search, page, pageSize));
    }

    // My Listings: produk milik sendiri (termasuk yang sold)
    [HttpGet("mine")]
    public async Task<ActionResult<PagedResult<ProductListItemDto>>> GetMine(
        [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 8)
    {
        var query = _db.Products.AsNoTracking()
            .Where(p => p.SellerId == CurrentUserId);

        return Ok(await BuildPage(query, search, page, pageSize));
    }

    // ---------- DETAIL ----------

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDetailDto>> GetById(int id)
    {
        var product = await _db.Products.AsNoTracking()
            .Include(p => p.Seller)
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound(new { message = "Produk tidak ditemukan" });

        var isOwner = product.SellerId == CurrentUserId;

        // pembeli tidak boleh melihat produk yang sudah sold
        if (product.IsSold && !isOwner)
            return NotFound(new { message = "Produk tidak ditemukan" });

        return Ok(ToDetail(product, isOwner));
    }

    // ---------- TAMBAH ----------

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] CreateProductForm form)
    {
        ValidateFields(form.Name, form.Price, form.Description);
        ValidatePhotos(0, form.Photos);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var product = new Product
        {
            SellerId = CurrentUserId,
            Name = form.Name!.Trim(),
            Price = form.Price,
            Description = form.Description!.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        var order = 0;
        foreach (var file in form.Photos)
        {
            product.Images.Add(new ProductImage
            {
                Path = await _files.SaveAsync(file, "products"),
                SortOrder = order++
            });
        }

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return Ok(new { id = product.Id });
    }

    // ---------- UBAH ----------

    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(int id, [FromForm] UpdateProductForm form)
    {
        var product = await _db.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound(new { message = "Produk tidak ditemukan" });
        if (product.SellerId != CurrentUserId)
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Produk ini bukan milik Anda" });

        var keep = form.KeepImageIds ?? new List<int>();
        var toRemove = product.Images.Where(i => !keep.Contains(i.Id)).ToList();
        var remaining = product.Images.Where(i => keep.Contains(i.Id)).OrderBy(i => i.SortOrder).ToList();

        ValidateFields(form.Name, form.Price, form.Description);
        ValidatePhotos(remaining.Count, form.NewPhotos);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        product.Name = form.Name!.Trim();
        product.Price = form.Price;
        product.Description = form.Description!.Trim();

        _db.RemoveRange(toRemove);

        var order = 0;
        foreach (var image in remaining) image.SortOrder = order++;

        foreach (var file in form.NewPhotos)
        {
            product.Images.Add(new ProductImage
            {
                Path = await _files.SaveAsync(file, "products"),
                SortOrder = order++
            });
        }

        await _db.SaveChangesAsync();

        foreach (var image in toRemove) _files.Delete(image.Path);

        return NoContent();
    }

    // ---------- HAPUS ----------

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound(new { message = "Produk tidak ditemukan" });
        if (product.SellerId != CurrentUserId)
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Produk ini bukan milik Anda" });

        // hapus data turunan dulu supaya tidak terhalang foreign key
        _db.RemoveRange(await _db.Set<Comment>().Where(c => c.ProductId == id).ToListAsync());
        _db.RemoveRange(await _db.Set<Notification>().Where(n => n.ProductId == id).ToListAsync());
        _db.RemoveRange(product.Images);
        _db.Products.Remove(product);

        await _db.SaveChangesAsync();

        foreach (var image in product.Images) _files.Delete(image.Path);

        return NoContent();
    }

    // ---------- TANDAI SOLD ----------

    [HttpPost("{id:int}/sold")]
    public async Task<IActionResult> MarkAsSold(int id)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound(new { message = "Produk tidak ditemukan" });
        if (product.SellerId != CurrentUserId)
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Produk ini bukan milik Anda" });

        product.IsSold = true;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // ---------- BANTUAN ----------

    private void ValidateFields(string? name, decimal price, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            ModelState.AddModelError("name", "Nama produk wajib diisi");

        if (price <= 0)
            ModelState.AddModelError("price", "Harga harus lebih besar dari 0");

        if (string.IsNullOrWhiteSpace(description))
            ModelState.AddModelError("description", "Deskripsi wajib diisi");
        else if (description.Trim().Length > 2000)
            ModelState.AddModelError("description", "Deskripsi maksimal 2000 karakter");
    }

    private void ValidatePhotos(int existingCount, List<IFormFile> newPhotos)
    {
        var total = existingCount + newPhotos.Count;

        if (total < 1)
            ModelState.AddModelError("photos", "Minimal 1 foto");
        else if (total > MaxPhotos)
            ModelState.AddModelError("photos", "Maksimal 10 foto");

        foreach (var file in newPhotos)
        {
            if (file.Length == 0 || !ImageRules.HasAllowedExtension(file))
            {
                ModelState.AddModelError("photos", "Format foto harus JPG atau PNG");
                break;
            }

            if (file.Length > ImageRules.MaxProductPhotoBytes)
            {
                ModelState.AddModelError("photos", "Ukuran foto maksimal 10MB");
                break;
            }
        }
    }

    private ProductDetailDto ToDetail(Product p, bool isOwner) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Price = p.Price,
        Description = p.Description,
        IsSold = p.IsSold,
        IsOwner = isOwner,
        CreatedAt = AsUtc(p.CreatedAt),
        Images = p.Images
            .OrderBy(i => i.SortOrder)
            .Select(i => new ProductImageDto { Id = i.Id, Url = FileUrl(i.Path)! })
            .ToList(),
        Seller = new SellerInfoDto
        {
            Id = p.SellerId,
            Name = FullName(p.Seller.FirstName, p.Seller.LastName),
            PhotoUrl = FileUrl(p.Seller.PhotoPath),
            LastActiveAt = AsUtc(p.Seller.LastActiveAt)
        }
    };

    private async Task<PagedResult<ProductListItemDto>> BuildPage(
        IQueryable<Product> query, string? search, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > MaxItems) pageSize = 8;

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search.Trim()));

        var total = Math.Min(await query.CountAsync(), MaxItems);

        var skip = (page - 1) * pageSize;
        var take = Math.Max(0, Math.Min(pageSize, MaxItems - skip));

        var rows = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip(skip)
            .Take(take)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Price,
                p.IsSold,
                p.CreatedAt,
                SellerFirst = p.Seller.FirstName,
                SellerLast = p.Seller.LastName,
                Image = p.Images.OrderBy(i => i.SortOrder)
                                .Select(i => i.Path)
                                .FirstOrDefault()
            })
            .ToListAsync();

        var items = rows.Select(r => new ProductListItemDto
        {
            Id = r.Id,
            Name = r.Name,
            Price = r.Price,
            IsSold = r.IsSold,
            CreatedAt = AsUtc(r.CreatedAt),
            ImageUrl = FileUrl(r.Image),
            SellerName = FullName(r.SellerFirst, r.SellerLast)
        }).ToList();

        return new PagedResult<ProductListItemDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }
}
