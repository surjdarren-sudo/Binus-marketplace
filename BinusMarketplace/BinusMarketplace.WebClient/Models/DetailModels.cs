namespace BinusMarketplace.WebClient.Models;

public class ProductImageItem
{
    public int Id { get; set; }
    public string Url { get; set; } = "";
}

public class SellerInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? PhotoUrl { get; set; }
    public DateTime? LastActiveAt { get; set; }
}

public class ProductInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string Description { get; set; } = "";
    public bool IsSold { get; set; }
    public bool IsOwner { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<ProductImageItem> Images { get; set; } = new();
    public SellerInfo Seller { get; set; } = new();
}

public class CommentItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = "";
    public string? UserPhotoUrl { get; set; }
    public string Text { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class NewComment
{
    public string Text { get; set; } = "";
}

public class ServerProblem
{
    public Dictionary<string, string[]>? Errors { get; set; }
}

