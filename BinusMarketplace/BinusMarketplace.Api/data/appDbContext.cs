using BinusMarketplace.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<AppUser>().HasIndex(u => u.Username).IsUnique();
        b.Entity<AppUser>().Property(u => u.Username).HasMaxLength(50);

        b.Entity<Product>().Property(p => p.Price).HasColumnType("decimal(18,0)");
        b.Entity<Product>().Property(p => p.Name).HasMaxLength(200);
        b.Entity<Product>().Property(p => p.Description).HasMaxLength(2000);

        b.Entity<Comment>().Property(c => c.Text).HasMaxLength(500);

        // Hindari multiple cascade path di SQL Server
        b.Entity<Comment>().HasOne(c => c.User).WithMany().OnDelete(DeleteBehavior.Restrict);
        b.Entity<Notification>().HasOne(n => n.Recipient).WithMany().OnDelete(DeleteBehavior.Restrict);
        b.Entity<Notification>().HasOne(n => n.Sender).WithMany().OnDelete(DeleteBehavior.Restrict);
        b.Entity<Notification>().HasOne(n => n.Product).WithMany().OnDelete(DeleteBehavior.Cascade);
    }
}