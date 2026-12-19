using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.WebClient.Models;

public class LoginRequest
{
    [Required(ErrorMessage = "Username wajib diisi")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Password wajib diisi")]
    public string Password { get; set; } = "";
}

public class RegisterRequest : IValidatableObject
{
    [Required(ErrorMessage = "Username wajib diisi")]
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
    public string Gender { get; set; } = "Male";

    [Required(ErrorMessage = "Nomor telepon wajib diisi")]
    [RegularExpression(@"^\d+$", ErrorMessage = "Nomor telepon hanya boleh berisi angka")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Alamat wajib diisi")]
    public string Address { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (BirthDate is null) yield break;

        var today = DateTime.Today;

        if (BirthDate.Value.Date > today)
            yield return new ValidationResult("Tanggal lahir tidak boleh di masa depan", new[] { nameof(BirthDate) });
        else if (BirthDate.Value.Date > today.AddYears(-13))
            yield return new ValidationResult("Usia minimal 13 tahun", new[] { nameof(BirthDate) });
    }
}

public class LoginResponse
{
    public string Token { get; set; } = "";
}
