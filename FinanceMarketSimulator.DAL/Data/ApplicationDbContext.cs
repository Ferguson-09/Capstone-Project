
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
                .HasForeignKey<Wallet>(w => w.UserId);

            // Wallet and Trade relationship
            builder.Entity<Trade>()
                .HasOne<Wallet>()
                .WithMany()
                .HasForeignKey(t => t.WalletId);

            // Asset and Trade relationship
            builder.Entity<Trade>()
                .HasOne<Asset>()
                .WithMany()
                .HasForeignKey(t => t.AssetId);

            // Wallet and Holding relationship
            builder.Entity<Holding>()
                .HasOne<Wallet>()
                .WithMany()
                .HasForeignKey(h => h.WalletId);

            // Asset and Holding relationship
            builder.Entity<Holding>()
                .HasOne<Asset>()
                .WithMany()
                .HasForeignKey(h => h.AssetId);

            // Prevent duplicate holdings for the same asset
            builder.Entity<Holding>()
                .HasIndex(h => new { h.WalletId, h.AssetId })
                .IsUnique();
        }
    }
}
