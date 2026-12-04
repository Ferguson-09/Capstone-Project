using FinanceMarketSimulator.DAL.Data;
using FinanceMarketSimulator.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceMarketSimulator.BLL.Services
{
    public class PortfolioService
    {
        private readonly ApplicationDbContext _context;
        public PortfolioService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Wallet?> GetWalletAsync(string userId)
        {
            return await _context.Wallets
                .FirstOrDefaultAsync(w => w.UserId == userId);
        }
        public async Task<List<Holding>> GetHoldingsAsync(string userId)
        {
            return await _context.Holdings
                .Where(h => h.UserId == userId)
                .ToListAsync();
        }
        public async Task<List<Trade>> GetTradeHistoryAsync(string userId)
        {
            var wallet = await GetWalletAsync(userId);

            if (wallet == null)
            {
                return new List<Trade>();
            }

            return await _context.Trades
                .Where(t => t.WalletId == wallet.Id)
                .OrderByDescending(t => t.TradeDate)
                .ToListAsync();
        }

        public async Task<decimal> GetPortfolioValueAsync(string userId)
        {
            var wallet = await GetWalletAsync(userId);

            if (wallet == null)
            {
                return 0;
            }

            var holdings = await GetHoldingsAsync(userId);

            decimal totalValue = wallet.Balance;

            foreach (var holding in holdings)
            {
                var asset = await _context.Assets
                    .FindAsync(holding.AssetId);

                if (asset != null)
                {
                    totalValue += holding.Quantity * asset.CurrentPrice;
                }
            }

            return totalValue;
        }

        public async Task<decimal> GetProfitLossAsync(string userId)
        {
            var holdings = await GetHoldingsAsync(userId);

            decimal profitLoss = 0;

            foreach (var holding in holdings)
            {
                var asset = await _context.Assets
                    .FindAsync(holding.AssetId);

                if (asset != null)
                {
                    profitLoss +=
                        (asset.CurrentPrice - holding.AveragePurchasePrice)
                        * holding.Quantity;
                }
            }
            return profitLoss;
        }
    }
}
