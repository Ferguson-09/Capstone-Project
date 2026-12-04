
using System.Data;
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

            if (decimal.Round(quantity, 8) != quantity)
            {
                return "Quantity cannot exceed 8 decimal places.";
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var wallet = await _context.Wallets
                .FirstOrDefaultAsync(w => w.UserId == userId);

            if (wallet == null)
            {
                return "Wallet not found.";
            }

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

            decimal totalCost = decimal.Round(
                asset.CurrentPrice * quantity, 2);

            if (totalCost <= 0)
            {
                return "Purchase amount is too small.";
            }

            if (wallet.Balance < totalCost)
            {
                return "Insufficient wallet balance.";
            }

            var holding = await _context.Holdings
                .FirstOrDefaultAsync(h =>
                    h.UserId == userId &&
                    h.AssetId == assetId);

            if (holding == null)
            {
                holding = new Holding
                {
                    UserId = userId,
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

                decimal newCost = asset.CurrentPrice * quantity;

                decimal newQuantity = holding.Quantity + quantity;

                holding.AveragePurchasePrice = decimal.Round(
                    (existingCost + newCost) / newQuantity, 8);

                holding.Quantity = newQuantity;
            }

            wallet.Balance -= totalCost;

            var trade = new Trade
            {
                WalletId = wallet.Id,
                AssetId = assetId,
                Type = TradeType.Buy,
                Quantity = quantity,
                PriceAtExecution = asset.CurrentPrice,
                TotalAmount = totalCost,
                TradeDate = DateTime.UtcNow
            };

            _context.Trades.Add(trade);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return "Asset purchased successfully.";
        }

        public async Task<string> SellAssetAsync(
            string userId, int assetId, decimal quantity)
        {
            if (quantity <= 0)
            {
                return "Quantity must be greater than zero.";
            }

            if (decimal.Round(quantity, 8) != quantity)
            {
                return "Quantity cannot exceed 8 decimal places.";
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var wallet = await _context.Wallets
                .FirstOrDefaultAsync(w => w.UserId == userId);

            if (wallet == null)
            {
                return "Wallet not found.";
            }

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

            var holding = await _context.Holdings
                .FirstOrDefaultAsync(h =>
                    h.UserId == userId &&
                    h.AssetId == assetId);

            if (holding == null || holding.Quantity < quantity)
            {
                return "Insufficient asset quantity.";
            }

            decimal totalAmount = decimal.Round(
                asset.CurrentPrice * quantity, 2);

            if (totalAmount <= 0)
            {
                return "Sale amount is too small.";
            }

            wallet.Balance += totalAmount;

            holding.Quantity -= quantity;

            if (holding.Quantity == 0)
            {
                _context.Holdings.Remove(holding);
            }

            var trade = new Trade
            {
                WalletId = wallet.Id,
                AssetId = assetId,
                Type = TradeType.Sell,
                Quantity = quantity,
                PriceAtExecution = asset.CurrentPrice,
                TotalAmount = totalAmount,
                TradeDate = DateTime.UtcNow
            };

            _context.Trades.Add(trade);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return "Asset sold successfully.";
        }
    }
}
