using Microsoft.AspNetCore.Http;

namespace BinusMarketplace.Api.Dtos;

public class ProfileDto
{
    public string Username { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string? LastName { get; set; }
    public DateTime BirthDate { get; set; }
    public string Gender { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
    public string? PhotoUrl { get; set; }
}
public class UpdateProfileForm
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public IFormFile? Photo { get; set; }
}

public class ChangePasswordDto
{
    public string? CurrentPassword { get; set; }
    public string? NewPassword { get; set; }
    public string? ConfirmNewPassword { get; set; }
}
