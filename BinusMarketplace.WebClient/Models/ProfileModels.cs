namespace BinusMarketplace.WebClient.Models;

public class ProfileInfo
{
    public string Username { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string? LastName { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? PhotoUrl { get; set; }
}

public class ChangePasswordBody
{
    public string CurrentPassword { get; set; } = "";
    public string NewPassword { get; set; } = "";
    public string ConfirmNewPassword { get; set; } = "";
}

public class NotificationItem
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

public class NotificationList
{
    public int UnreadCount { get; set; }
    public List<NotificationItem> Items { get; set; } = new();
}
