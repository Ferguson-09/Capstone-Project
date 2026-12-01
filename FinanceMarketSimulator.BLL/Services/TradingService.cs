using FinanceMarketSimulator.DAL.Data;
using FinanceMarketSimulator.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceMarketSimulator.BLL.Services
{
    public class TradingService
    {
        private readonly ApplicationDbContext _context;

        public TradingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> BuyAssetAsync(
            string userId, int assetId, decimal quantity)
        {
            if (quantity <= 0)
            {
                return "Quantity must be greater than zero.";
            }

            // Find the user's wallet
            var wallet = await _context.Wallets
                .FirstOrDefaultAsync(w => w.UserId == userId);

            if (wallet == null)
            {
                return "Wallet not found.";
            }

            // Find the asset
            var asset = await _context.Assets
                .FirstOrDefaultAsync(a => a.Id == assetId);

            if (asset == null || !asset.IsActive)
            {
                return "Asset is not available.";
            }

            if (asset.CurrentPrice <= 0)
            {
                return "Invalid asset price.";
            }

            // Calculate purchase cost
            decimal totalCost = asset.CurrentPrice * quantity;

            if (wallet.Balance < totalCost)
            {
                return "Insufficient wallet balance.";
            }

            // Find existing holding
            var holding = await _context.Holdings
                .FirstOrDefaultAsync(h =>
                    h.WalletId == wallet.Id &&
                    h.AssetId == assetId);

            if (holding == null)
            {
                holding = new Holding
                {
                    WalletId = wallet.Id,
                    AssetId = assetId,
                    Quantity = quantity,
                    AveragePurchasePrice = asset.CurrentPrice
                };

                _context.Holdings.Add(holding);
            }
            else
            {
                decimal existingCost =
                    holding.Quantity * holding.AveragePurchasePrice;

                decimal newQuantity = holding.Quantity + quantity;

                holding.AveragePurchasePrice =
                    (existingCost + totalCost) / newQuantity;

                holding.Quantity = newQuantity;
            }

            // Deduct money from wallet
            wallet.Balance -= totalCost;

            // Record the transaction
            var trade = new Trade
            {
                WalletId = wallet.Id,
                AssetId = assetId,
                Type = TradeType.Buy,
                Quantity = quantity,
                PricePerUnit = asset.CurrentPrice,
                TotalAmount = totalCost,
                TradeDate = DateTime.UtcNow
            };

            _context.Trades.Add(trade);

            // Save all changes
            await _context.SaveChangesAsync();

            return "Asset purchased successfully.";
        }
                public async Task<string> SellAssetAsync(
            string userId, int assetId, decimal quantity)
        {
            if (quantity <= 0)
            {
                return "Quantity must be greater than zero.";
            }

            // Find the user's wallet
            var wallet = await _context.Wallets
                .FirstOrDefaultAsync(w => w.UserId == userId);

            if (wallet == null)
            {
                return "Wallet not found.";
            }

            // Find the asset
            var asset = await _context.Assets
                .FirstOrDefaultAsync(a => a.Id == assetId);

            if (asset == null || !asset.IsActive)
            {
                return "Asset is not available.";
            }

            if (asset.CurrentPrice <= 0)
            {
                return "Invalid asset price.";
            }

            // Find the user's holding
            var holding = await _context.Holdings
                .FirstOrDefaultAsync(h =>
                    h.WalletId == wallet.Id &&
                    h.AssetId == assetId);

            if (holding == null || holding.Quantity < quantity)
            {
                return "Insufficient asset quantity.";
            }

            // Calculate the sale amount
            decimal totalAmount = asset.CurrentPrice * quantity;

            // Add money to the wallet
            wallet.Balance += totalAmount;

            // Reduce holding quantity
            holding.Quantity -= quantity;

            // Remove holding if all units are sold
            if (holding.Quantity == 0)
            {
                _context.Holdings.Remove(holding);
            }

            // Record the sell transaction
            var trade = new Trade
            {
                WalletId = wallet.Id,
                AssetId = assetId,
                Type = TradeType.Sell,
                Quantity = quantity,
                PricePerUnit = asset.CurrentPrice,
                TotalAmount = totalAmount,
                TradeDate = DateTime.UtcNow
            };

            _context.Trades.Add(trade);

            // Save all changes
            await _context.SaveChangesAsync();

            return "Asset sold successfully.";
        }
    }
}