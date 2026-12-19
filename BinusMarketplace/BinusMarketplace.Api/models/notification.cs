namespace BinusMarketplace.Api.Models;

public class Notification
{
    public int Id { get; set; }
    public int RecipientId { get; set; }
    public AppUser Recipient { get; set; } = null!;
    public int SenderId { get; set; }
    public AppUser Sender { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string MessagePreview { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; }
}