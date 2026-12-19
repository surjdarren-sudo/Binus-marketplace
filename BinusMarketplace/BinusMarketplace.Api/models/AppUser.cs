namespace BinusMarketplace.Api.Models;

public class AppUser
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string? LastName { get; set; }
    public DateTime BirthDate { get; set; }
    public string Gender { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
    public string? PhotoPath { get; set; }
    public DateTime LastActiveAt { get; set; } = DateTime.UtcNow;
    public int FailedLoginCount { get; set; }
    public DateTime? LockedUntil { get; set; }

    public List<Product> Products { get; set; } = new();
}