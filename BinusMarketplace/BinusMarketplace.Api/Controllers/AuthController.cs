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
public class AuthController : ApiBaseController
{
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(5);

    private readonly AppDbContext _context;
    private readonly ITokenService _tokens;

    public AuthController(AppDbContext context, ITokenService tokens)
    {
        _context = context;
        _tokens = tokens;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterDto req)
    {
        var birth = req.BirthDate!.Value.Date;
        var today = DateTime.Today;

        if (birth > today)
        {
            ModelState.AddModelError(nameof(req.BirthDate), "Tanggal lahir tidak boleh di masa depan");
            return ValidationProblem(ModelState);
        }

        var age = today.Year - birth.Year;
        if (birth > today.AddYears(-age)) age--;
        if (age < 13)
        {
            ModelState.AddModelError(nameof(req.BirthDate), "Usia minimal untuk mendaftar adalah 13 tahun");
            return ValidationProblem(ModelState);
        }

        var username = req.Username.Trim();
        if (await _context.Users.AnyAsync(u => u.Username == username))
            return Conflict(new { message = "Username telah digunakan, silakan pilih yang lain" });

        var user = new AppUser
        {
            Username = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            FirstName = req.FirstName.Trim(),
            LastName = req.LastName.Trim(),
            BirthDate = birth,
            Gender = req.Gender,
            Phone = req.Phone.Trim(),
            Address = req.Address.Trim(),
            LastActiveAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Username telah digunakan, silakan pilih yang lain" });
        }

        return Ok(new { message = "Registrasi berhasil!" });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginDto req)
    {
        var username = req.Username.Trim();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

        if (user == null)
            return Unauthorized(new { message = "Username atau password salah" });

        if (user.LockedUntil != null && user.LockedUntil > DateTime.UtcNow)
            return StatusCode(StatusCodes.Status429TooManyRequests,
                new { message = "Terlalu banyak percobaan, coba lagi nanti" });

        if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
        {
            user.FailedLoginCount++;
            var locked = user.FailedLoginCount >= MaxFailedAttempts;
            if (locked)
            {
                user.LockedUntil = DateTime.UtcNow.Add(LockDuration);
                user.FailedLoginCount = 0;
            }
            await _context.SaveChangesAsync();

            return locked
                ? StatusCode(StatusCodes.Status429TooManyRequests,
                    new { message = "Terlalu banyak percobaan, coba lagi nanti" })
                : Unauthorized(new { message = "Username atau password salah" });
        }

        user.FailedLoginCount = 0;
        user.LockedUntil = null;
        user.LastActiveAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var (token, expires) = _tokens.Create(user);
        return Ok(new LoginResponseDto
        {
            Token = token,
            ExpiresAt = expires,
            UserId = user.Id,
            Username = user.Username,
            FullName = FullName(user.FirstName, user.LastName),
            PhotoUrl = FileUrl(user.PhotoPath)
        });
    }
}