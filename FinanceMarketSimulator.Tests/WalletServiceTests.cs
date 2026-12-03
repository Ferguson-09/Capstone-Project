
using FinanceMarketSimulator.BLL.Services;
using FinanceMarketSimulator.DAL.Data;
using FinanceMarketSimulator.DAL.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FinanceMarketSimulator.Tests
{
    public class WalletServiceTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly ApplicationDbContext _context;
        private readonly WalletService _service;

        public WalletServiceTests()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(_connection)
                    .Options;

            _context = new ApplicationDbContext(options);
            _context.Database.EnsureCreated();

            _context.Users.Add(new ApplicationUser
            {
                Id = "test-user",
                UserName = "testuser"
            });

            _context.SaveChanges();

            _service = new WalletService(_context);
        }

        [Fact]
        public async Task CreateWallet_Successfully()
        {
            var wallet = await _service.CreateWalletAsync("test-user");

            Assert.Equal("test-user", wallet.UserId);
            Assert.Equal(100000m, wallet.Balance);
            Assert.Single(_context.Wallets);
        }

        [Fact]
        public async Task CreateWallet_AlreadyExists()
        {
            var wallet = await _service.CreateWalletAsync("test-user");

            wallet.Balance = 95000m;
            await _context.SaveChangesAsync();

            var existingWallet =
                await _service.CreateWalletAsync("test-user");

            Assert.Equal(wallet.Id, existingWallet.Id);
            Assert.Equal(95000m, existingWallet.Balance);
            Assert.Single(_context.Wallets);
        }

        [Fact]
        public async Task CreateWallet_UserNotFound()
        {
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateWalletAsync("unknown-user"));

            Assert.Empty(_context.Wallets);
        }

        public void Dispose()
        {
            _context.Dispose();
            _connection.Dispose();
        }
    }
}
