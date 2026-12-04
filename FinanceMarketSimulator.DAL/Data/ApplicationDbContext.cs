
using FinanceMarketSimulator.DAL.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FinanceMarketSimulator.DAL.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Asset> Assets { get; set; }

        public DbSet<Wallet> Wallets { get; set; }

        public DbSet<Trade> Trades { get; set; }

        public DbSet<Holding> Holdings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // User and Wallet relationship
            builder.Entity<Wallet>()
                .HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<Wallet>(w => w.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Wallet and Trade relationship
            builder.Entity<Trade>()
                .HasOne<Wallet>()
                .WithMany()
                .HasForeignKey(t => t.WalletId)
                .OnDelete(DeleteBehavior.Restrict);

            // Asset and Trade relationship
            builder.Entity<Trade>()
                .HasOne<Asset>()
                .WithMany()
                .HasForeignKey(t => t.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            // User and Holding relationship
            builder.Entity<Holding>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(h => h.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Asset and Holding relationship
            builder.Entity<Holding>()
                .HasOne<Asset>()
                .WithMany()
                .HasForeignKey(h => h.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            // One holding per user and asset
            builder.Entity<Holding>()
                .HasIndex(h => new { h.UserId, h.AssetId })
                .IsUnique();

            // Decimal precision
            builder.Entity<Asset>()
                .Property(a => a.CurrentPrice)
                .HasPrecision(18, 8);

            builder.Entity<Wallet>()
                .Property(w => w.Balance)
                .HasPrecision(18, 2);

            builder.Entity<Holding>()
                .Property(h => h.Quantity)
                .HasPrecision(18, 8);

            builder.Entity<Holding>()
                .Property(h => h.AveragePurchasePrice)
                .HasPrecision(18, 8);

            builder.Entity<Trade>()
                .Property(t => t.Quantity)
                .HasPrecision(18, 8);

            builder.Entity<Trade>()
                .Property(t => t.PriceAtExecution)
                .HasPrecision(18, 8);

            builder.Entity<Trade>()
                .Property(t => t.TotalAmount)
                .HasPrecision(18, 2);

            // Sample assets
            var seedDate = new DateTime(
                2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.Entity<Asset>().HasData(
                new Asset
                {
                    Id = 1,
                    Symbol = "AAPL",
                    Name = "Apple",
                    Type = AssetType.Stock,
                    CurrentPrice = 200m,
                    LastUpdated = seedDate,
                    IsActive = true
                },
                new Asset
                {
                    Id = 2,
                    Symbol = "MSFT",
                    Name = "Microsoft",
                    Type = AssetType.Stock,
                    CurrentPrice = 420m,
                    LastUpdated = seedDate,
                    IsActive = true
                },
                new Asset
                {
                    Id = 3,
                    Symbol = "TSLA",
                    Name = "Tesla",
                    Type = AssetType.Stock,
                    CurrentPrice = 250m,
                    LastUpdated = seedDate,
                    IsActive = true
                },
                new Asset
                {
                    Id = 4,
                    Symbol = "BTC",
                    Name = "Bitcoin",
                    Type = AssetType.Cryptocurrency,
                    CurrentPrice = 95000m,
                    LastUpdated = seedDate,
                    IsActive = true
                },
                new Asset
                {
                    Id = 5,
                    Symbol = "ETH",
                    Name = "Ethereum",
                    Type = AssetType.Cryptocurrency,
                    CurrentPrice = 3500m,
                    LastUpdated = seedDate,
                    IsActive = true
                }
            );
        }
    }
}
