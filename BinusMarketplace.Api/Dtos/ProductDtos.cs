using Microsoft.AspNetCore.Http;

namespace BinusMarketplace.Api.Dtos;

public class ProductListItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public string SellerName { get; set; } = "";
    public bool IsSold { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
}

public class ProductImageDto
{
    public int Id { get; set; }
    public string Url { get; set; } = "";
}

public class SellerInfoDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? PhotoUrl { get; set; }
    public DateTime? LastActiveAt { get; set; }
}

public class ProductDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string Description { get; set; } = "";
    public bool IsSold { get; set; }
    public bool IsOwner { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<ProductImageDto> Images { get; set; } = new();
    public SellerInfoDto Seller { get; set; } = new();
}

public class CreateProductForm
{
    public string? Name { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public List<IFormFile> Photos { get; set; } = new();
}

public class UpdateProductForm
{
    public string? Name { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public List<int>? KeepImageIds { get; set; }
    public List<IFormFile> NewPhotos { get; set; } = new();
}
