using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace BinusMarketplace.Api.Services;

public static class ImageRules
{
    public const long MaxProductPhotoBytes = 10 * 1024 * 1024;
    public const long MaxProfilePhotoBytes = 2 * 1024 * 1024;

    public static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

    public static bool HasAllowedExtension(IFormFile file)
        => AllowedExtensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant());
}

public interface IFileStorage
{
    Task<string> SaveAsync(IFormFile file, string folder);
    void Delete(string? relativePath);
}

public class FileStorage : IFileStorage
{
    private readonly string _root;

    public FileStorage(IWebHostEnvironment env)
    {
        var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
        _root = Path.GetFullPath(Path.Combine(webRoot, "uploads"));
    }

    
    public async Task<string> SaveAsync(IFormFile file, string folder)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{ext}";
        var dir = Path.Combine(_root, folder);
        Directory.CreateDirectory(dir);

        await using var stream = File.Create(Path.Combine(dir, fileName));
        await file.CopyToAsync(stream);

        return $"uploads/{folder}/{fileName}";
    }

    public void Delete(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return;

        if (Path.GetFileName(relativePath).StartsWith("seed-")) return;

        var full = Path.GetFullPath(Path.Combine(_root, "..", relativePath));
        if (!full.StartsWith(_root, StringComparison.OrdinalIgnoreCase)) return;

        if (File.Exists(full)) File.Delete(full);
    }
}
