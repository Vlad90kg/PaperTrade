using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PaperTrade.Core.Entities;
using PaperTrade.Core.Interfaces;
using PaperTrade.Infrastructure.Identity;

namespace PaperTrade.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser>(options), IUnitOfWork   
{
    public DbSet<AssetType> AssetTypes => Set<AssetType>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<PriceRecord> PriceRecords => Set<PriceRecord>();
    public DbSet<Portfolio> Portfolios => Set<Portfolio>();
    public DbSet<Trade> Trades => Set<Trade>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);  

        b.Entity<AssetType>(e =>
        {
            e.Property(t => t.Name).HasMaxLength(50);
            e.HasData(
                new AssetType { Id = 1, Name = "Stock" },
                new AssetType { Id = 2, Name = "Future" });
        });

        b.Entity<Asset>(e =>
        {
            e.Property(a => a.Symbol).HasMaxLength(20);
            e.Property(a => a.Name).HasMaxLength(100);
            e.HasIndex(a => a.Symbol).IsUnique();
            e.Property(a => a.Multiplier).HasPrecision(18, 4);
            e.Property(a => a.MarginPercent).HasPrecision(5, 4);
            e.HasOne(a => a.AssetType).WithMany(t => t.Assets)
             .HasForeignKey(a => a.AssetTypeId).OnDelete(DeleteBehavior.Restrict);

            e.HasData(
                new Asset { Id = 1, Symbol = "AAPL", Name = "Apple Inc.",      AssetTypeId = 1, Multiplier = 1,    MarginPercent = 1 },
                new Asset { Id = 2, Symbol = "XOM",  Name = "Exxon Mobil",     AssetTypeId = 1, Multiplier = 1,    MarginPercent = 1 },
                new Asset { Id = 3, Symbol = "SHEL", Name = "Shell plc",       AssetTypeId = 1, Multiplier = 1,    MarginPercent = 1 },
                new Asset { Id = 4, Symbol = "BZ",   Name = "Brent Crude Oil", AssetTypeId = 2, Multiplier = 1000, MarginPercent = 0.10m },
                new Asset { Id = 5, Symbol = "GC",   Name = "Gold",            AssetTypeId = 2, Multiplier = 100,  MarginPercent = 0.10m },
                new Asset { Id = 6, Symbol = "ES",   Name = "S&P 500 E-mini",  AssetTypeId = 2, Multiplier = 50,   MarginPercent = 0.10m });
        });

        b.Entity<PriceRecord>(e =>
        {
            e.Property(p => p.Close).HasPrecision(18, 4);
            e.HasIndex(p => new { p.AssetId, p.Date }).IsUnique();  
            e.HasOne(p => p.Asset).WithMany(a => a.Prices)
             .HasForeignKey(p => p.AssetId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Portfolio>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(100);
            e.Property(p => p.StartingCash).HasPrecision(18, 2);
            e.Property(p => p.CashBalance).HasPrecision(18, 2);
            e.HasOne<AppUser>().WithMany()
             .HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Trade>(e =>
        {
            e.Property(t => t.Quantity).HasPrecision(18, 4);
            e.Property(t => t.EntryPrice).HasPrecision(18, 4);
            e.Property(t => t.ExitPrice).HasPrecision(18, 4);
            e.Property(t => t.ReservedCash).HasPrecision(18, 2);
            e.Property(t => t.Direction).HasConversion<string>().HasMaxLength(10);   
            e.Property(t => t.Status).HasConversion<string>().HasMaxLength(10);
            e.HasOne(t => t.Portfolio).WithMany(p => p.Trades)
             .HasForeignKey(t => t.PortfolioId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(t => t.Asset).WithMany(a => a.Trades)
             .HasForeignKey(t => t.AssetId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}