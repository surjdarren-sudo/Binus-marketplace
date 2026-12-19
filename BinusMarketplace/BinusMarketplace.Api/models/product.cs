namespace BinusMarketplace.Api.Models;

public class Product
{
    public int Id { get; set; }
    public int SellerId { get; set; }
    public AppUser Seller { get; set; } = null!;
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string Description { get; set; } = "";
    public bool IsSold { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<ProductImage> Images { get; set; } = new();
    public List<Comment> Comments { get; set; } = new();
}
