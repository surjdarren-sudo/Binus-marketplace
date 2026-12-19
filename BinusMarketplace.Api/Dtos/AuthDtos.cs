using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Api.Dtos;

public class RegisterDto
{
    [Required(ErrorMessage = "Username wajib diisi")]
    [StringLength(50, ErrorMessage = "Username maksimal 50 karakter")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "First Name wajib diisi")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Last Name wajib diisi")]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "Password wajib diisi")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Re-type Password wajib diisi")]
    [Compare(nameof(Password), ErrorMessage = "Kata sandi tidak cocok")]
    public string RePassword { get; set; } = "";

    [Required(ErrorMessage = "Tanggal lahir wajib diisi")]
    public DateTime? BirthDate { get; set; }

    [Required(ErrorMessage = "Gender wajib diisi")]
    [RegularExpression("^(Male|Female)$", ErrorMessage = "Gender tidak valid")]
    public string Gender { get; set; } = "";

    [Required(ErrorMessage = "Nomor telepon wajib diisi")]
    [RegularExpression("^[0-9]+$", ErrorMessage = "Nomor telepon hanya boleh berisi angka")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Address wajib diisi")]
    public string Address { get; set; } = "";
}

public class LoginDto
{
    [Required(ErrorMessage = "Username wajib diisi")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Password wajib diisi")]
    public string Password { get; set; } = "";
}

public class LoginResponseDto
{
    public string Token { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = "";
    public string FullName { get; set; } = "";
    public string? PhotoUrl { get; set; }
}