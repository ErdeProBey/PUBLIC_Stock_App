using Microsoft.EntityFrameworkCore;
using PokeTradeTrackerWeb.Models;

namespace PokeTradeTrackerWeb;

public class TradeContext : DbContext
{
    public DbSet<Website> Websites { get; set; }
    public DbSet<PaymentMethod> PaymentMethods { get; set; }
    public DbSet<Email> Emails { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductInkoop> ProductInkopen { get; set; }
    public DbSet<ProductVerkoop> ProductVerkopen { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=poketrade.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Unieke velden
        modelBuilder.Entity<Website>().HasIndex(w => w.Url).IsUnique();
        modelBuilder.Entity<Email>().HasIndex(e => e.Address).IsUnique();
        modelBuilder.Entity<PaymentMethod>().HasIndex(p => p.Name).IsUnique();
        modelBuilder.Entity<Product>().HasIndex(p => p.SKU).IsUnique();

        // Relaties ProductInkoop
        modelBuilder.Entity<ProductInkoop>()
            .HasOne(pi => pi.Product)
            .WithMany()
            .HasForeignKey(pi => pi.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relaties ProductVerkoop
        modelBuilder.Entity<ProductVerkoop>()
            .HasOne(pv => pv.Product)
            .WithMany()
            .HasForeignKey(pv => pv.ProductId)
            .OnDelete(DeleteBehavior.Cascade);


    }
}
