using System.Text.RegularExpressions;
using Asp.Versioning;
using BinusMarketplace.Api.Data;
using BinusMarketplace.Api.Dtos;
using BinusMarketplace.Api.Models;
using BinusMarketplace.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class UsersController : ApiBaseController
{
    private readonly AppDbContext _db;
    private readonly IFileStorage _files;

    public UsersController(AppDbContext db, IFileStorage files)
    {
        _db = db;
        _files = files;
    }

    [HttpGet("me")]
    public async Task<ActionResult<ProfileDto>> GetMe()
    {
        var user = await _db.Set<AppUser>().AsNoTracking().FirstOrDefaultAsync(u => u.Id == CurrentUserId);
        if (user == null) return NotFound(new { message = "Pengguna tidak ditemukan" });

        return Ok(ToProfile(user));
    }

    [HttpPut("me")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ProfileDto>> UpdateMe([FromForm] UpdateProfileForm form)
    {
        if (string.IsNullOrWhiteSpace(form.FirstName))
            ModelState.AddModelError("firstName", "First Name wajib diisi");

        if (string.IsNullOrWhiteSpace(form.Phone))
            ModelState.AddModelError("phone", "Nomor telepon wajib diisi");
        else if (!Regex.IsMatch(form.Phone.Trim(), @"^\d+$"))
            ModelState.AddModelError("phone", "Nomor telepon hanya boleh berisi angka");

        if (string.IsNullOrWhiteSpace(form.Address))
            ModelState.AddModelError("address", "Alamat wajib diisi");

        if (form.Photo != null)
        {
            if (form.Photo.Length == 0 || !ImageRules.HasAllowedExtension(form.Photo))
                ModelState.AddModelError("photo", "Foto harus berformat JPG atau PNG");
            else if (form.Photo.Length > ImageRules.MaxProfilePhotoBytes)
                ModelState.AddModelError("photo", "Ukuran foto maksimal 2MB");
        }

        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var user = await _db.Set<AppUser>().FindAsync(CurrentUserId);
        if (user == null) return NotFound(new { message = "Pengguna tidak ditemukan" });

        var oldPhoto = user.PhotoPath;

        user.FirstName = form.FirstName!.Trim();
        user.LastName = string.IsNullOrWhiteSpace(form.LastName) ? null : form.LastName.Trim();
        user.Phone = form.Phone!.Trim();
        user.Address = form.Address!.Trim();

        if (form.Photo != null)
            user.PhotoPath = await _files.SaveAsync(form.Photo, "profiles");

        await _db.SaveChangesAsync();

        if (form.Photo != null) _files.Delete(oldPhoto);

        return Ok(ToProfile(user));
    }

    [HttpPut("me/password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CurrentPassword))
            ModelState.AddModelError("currentPassword", "Sandi saat ini wajib diisi");

        if (string.IsNullOrWhiteSpace(dto.NewPassword))
            ModelState.AddModelError("newPassword", "Sandi baru wajib diisi");

        if (string.IsNullOrWhiteSpace(dto.ConfirmNewPassword))
            ModelState.AddModelError("confirmNewPassword", "Konfirmasi sandi baru wajib diisi");
        else if (dto.NewPassword != dto.ConfirmNewPassword)
            ModelState.AddModelError("confirmNewPassword", "Sandi baru tidak cocok");

        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var user = await _db.Set<AppUser>().FindAsync(CurrentUserId);
        if (user == null) return NotFound(new { message = "Pengguna tidak ditemukan" });

        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
        {
            ModelState.AddModelError("currentPassword", "Sandi saat ini salah");
            return ValidationProblem(ModelState);
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    private ProfileDto ToProfile(AppUser u) => new()
    {
        Username = u.Username,
        FirstName = u.FirstName,
        LastName = u.LastName,
        BirthDate = u.BirthDate,
        Gender = u.Gender,
        Phone = u.Phone,
        Address = u.Address,
        PhotoUrl = FileUrl(u.PhotoPath)
    };
}
