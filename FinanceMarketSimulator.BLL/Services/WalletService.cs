using FinanceMarketSimulator.DAL.Data;
using FinanceMarketSimulator.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceMarketSimulator.BLL.Services
{
    public class WalletService
    {
        private readonly ApplicationDbContext _context;
        private const decimal StartingBalance = 100000m;
        public WalletService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Wallet> CreateWalletAsync(string userId)
        {
            var userExists = await _context.Users
                .AnyAsync(u => u.Id == userId);

            if (!userExists)
            {
                throw new InvalidOperationException("User not found.");
            }

            var existingWallet = await _context.Wallets
                .FirstOrDefaultAsync(w => w.UserId == userId);

            if (existingWallet != null)
            {
                return existingWallet;
            }
            var wallet = new Wallet
            {
                UserId = userId,
                Balance = StartingBalance
            };

            _context.Wallets.Add(wallet);

            await _context.SaveChangesAsync();

            return wallet;
        }
    }
}
