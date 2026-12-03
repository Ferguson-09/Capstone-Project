
using FinanceMarketSimulator.BLL.Services;
using FinanceMarketSimulator.DAL.Data;
using FinanceMarketSimulator.DAL.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FinanceMarketSimulator.Tests
{
    public class PortfolioServiceTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly ApplicationDbContext _context;
        private readonly PortfolioService _service;

        public PortfolioServiceTests()
        {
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
                Balance = 9000m
            });

            // Create test asset
            _context.Assets.Add(new Asset
            {
                Id = 100,
                Symbol = "TEST",
                Name = "Test Stock",
                Type = AssetType.Stock,
                CurrentPrice = 250m,
                IsActive = true,
                LastUpdated = DateTime.UtcNow
            });

            // Create test holding
            _context.Holdings.Add(new Holding
            {
                WalletId = 1,
                AssetId = 100,
                Quantity = 5m,
                AveragePurchasePrice = 200m
            });

            // Create test trade
            _context.Trades.Add(new Trade
            {
                WalletId = 1,
                AssetId = 100,
                Type = TradeType.Buy,
                Quantity = 5m,
                PricePerUnit = 200m,
                TotalAmount = 1000m,
                TradeDate = DateTime.UtcNow
            });

            _context.SaveChanges();

            _service = new PortfolioService(_context);
        }

        [Fact]
        public async Task GetWallet_ReturnsCorrectWallet()
        {
            var wallet = await _service.GetWalletAsync("test-user");

            Assert.NotNull(wallet);
            Assert.Equal(9000m, wallet!.Balance);
        }

        [Fact]
        public async Task GetHoldings_ReturnsUserHoldings()
        {
            var holdings = await _service.GetHoldingsAsync("test-user");

            Assert.Single(holdings);
            Assert.Equal(5m, holdings[0].Quantity);
        }

        [Fact]
        public async Task GetTradeHistory_ReturnsTrades()
        {
            var trades = await _service.GetTradeHistoryAsync("test-user");

            Assert.Single(trades);
            Assert.Equal(TradeType.Buy, trades[0].Type);
            Assert.Equal(1000m, trades[0].TotalAmount);
        }

        [Fact]
        public async Task GetPortfolioValue_ReturnsCorrectValue()
        {
            var value = await _service.GetPortfolioValueAsync("test-user");

            Assert.Equal(10250m, value);
        }

        [Fact]
        public async Task GetProfitLoss_ReturnsCorrectProfit()
        {
            var profit = await _service.GetProfitLossAsync("test-user");

            Assert.Equal(250m, profit);
        }

        [Fact]
        public async Task GetWallet_UserNotFound()
        {
            var wallet = await _service.GetWalletAsync("unknown-user");

            Assert.Null(wallet);
        }

        public void Dispose()
        {
            _context.Dispose();
            _connection.Dispose();
        }
    }
}
