
using FinanceMarketSimulator.BLL.Services;
using FinanceMarketSimulator.DAL.Data;
using FinanceMarketSimulator.DAL.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FinanceMarketSimulator.Tests
{
    public class TradingServiceTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly ApplicationDbContext _context;
        private readonly TradingService _service;

        public TradingServiceTests()
        {
            // Create temporary testing database
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(_connection)
                    .Options;

            _context = new ApplicationDbContext(options);

            _context.Database.EnsureCreated();

            // Create test user
            _context.Users.Add(new ApplicationUser
            {
                Id = "test-user",
                UserName = "testuser"
            });

            // Create test wallet
            _context.Wallets.Add(new Wallet
            {
                Id = 1,
                UserId = "test-user",
                Balance = 10000m
            });

            // Create test asset
            _context.Assets.Add(new Asset
            {
                Id = 100,
                Symbol = "TEST",
                Name = "Test Stock",
                Type = AssetType.Stock,
                CurrentPrice = 200m,
                IsActive = true,
                LastUpdated = DateTime.UtcNow
            });

            _context.SaveChanges();

            _service = new TradingService(_context);
        }

        [Fact]
        public async Task BuyAsset_Successfully()
        {
            var result = await _service.BuyAssetAsync(
                "test-user", 100, 2m);

            var wallet = await _context.Wallets.FindAsync(1);

            var holding = await _context.Holdings
                .FirstOrDefaultAsync(h => h.AssetId == 100);

            var trade = await _context.Trades.SingleAsync();

            Assert.Equal("Asset purchased successfully.", result);
            Assert.Equal(9600m, wallet!.Balance);
            Assert.NotNull(holding);
            Assert.Equal(2m, holding!.Quantity);
            Assert.Equal(TradeType.Buy, trade.Type);
            Assert.Equal(400m, trade.TotalAmount);
        }

        [Fact]
        public async Task BuyAsset_InsufficientBalance()
        {
            var result = await _service.BuyAssetAsync(
                "test-user", 100, 100m);

            var wallet = await _context.Wallets.FindAsync(1);

            Assert.Equal("Insufficient wallet balance.", result);
            Assert.Equal(10000m, wallet!.Balance);
            Assert.Empty(_context.Trades);
            Assert.Empty(_context.Holdings);
        }

        [Fact]
        public async Task BuyAsset_ZeroQuantity()
        {
            var result = await _service.BuyAssetAsync(
                "test-user", 100, 0m);

            Assert.Equal(
                "Quantity must be greater than zero.", result);
        }

        [Fact]
        public async Task BuyAsset_UnavailableAsset()
        {
            var result = await _service.BuyAssetAsync(
                "test-user", 999, 2m);

            Assert.Equal("Asset is not available.", result);
        }

        [Fact]
        public async Task SellAsset_Successfully()
        {
            await _service.BuyAssetAsync(
                "test-user", 100, 5m);

            var result = await _service.SellAssetAsync(
                "test-user", 100, 2m);

            var wallet = await _context.Wallets.FindAsync(1);

            var holding = await _context.Holdings
                .FirstOrDefaultAsync(h => h.AssetId == 100);

            Assert.Equal("Asset sold successfully.", result);
            Assert.Equal(9400m, wallet!.Balance);
            Assert.NotNull(holding);
            Assert.Equal(3m, holding!.Quantity);
            Assert.Equal(2, await _context.Trades.CountAsync());
        }

        [Fact]
        public async Task SellAsset_InsufficientQuantity()
        {
            await _service.BuyAssetAsync(
                "test-user", 100, 2m);

            var result = await _service.SellAssetAsync(
                "test-user", 100, 5m);

            Assert.Equal("Insufficient asset quantity.", result);
        }

        [Fact]
        public async Task SellAsset_RemoveHolding()
        {
            await _service.BuyAssetAsync(
                "test-user", 100, 2m);

            var result = await _service.SellAssetAsync(
                "test-user", 100, 2m);

            var wallet = await _context.Wallets.FindAsync(1);

            Assert.Equal("Asset sold successfully.", result);
            Assert.Empty(_context.Holdings);
            Assert.Equal(10000m, wallet!.Balance);
        }

        public void Dispose()
        {
            _context.Dispose();
            _connection.Dispose();
        }
    }
}
