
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
    }
}
