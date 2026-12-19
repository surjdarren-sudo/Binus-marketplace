namespace BinusMarketplace.Api.Dtos;

public class NotificationDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string SenderName { get; set; } = "";
    public string? SenderPhotoUrl { get; set; }
    public string MessagePreview { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public bool IsRead { get; set; }
}

public class NotificationListDto
{
    public int UnreadCount { get; set; }
    public List<NotificationDto> Items { get; set; } = new();
}
