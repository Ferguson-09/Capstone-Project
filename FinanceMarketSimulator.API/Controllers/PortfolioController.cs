
using FinanceMarketSimulator.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FinanceMarketSimulator.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        private readonly PortfolioService _portfolioService;

        public PortfolioController(PortfolioService portfolioService)
        {
            _portfolioService = portfolioService;
        }

        // Get user's wallet
        [HttpGet("wallet")]
        public async Task<IActionResult> GetWallet()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var wallet = await _portfolioService
                .GetWalletAsync(userId);

            if (wallet == null)
            {
                return NotFound("Wallet not found.");
            }

            return Ok(wallet);
        }

        // Get user's holdings
        [HttpGet("holdings")]
        public async Task<IActionResult> GetHoldings()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var holdings = await _portfolioService
                .GetHoldingsAsync(userId);

            return Ok(holdings);
        }

        // Get user's trading history
        [HttpGet("history")]
        public async Task<IActionResult> GetTradeHistory()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var trades = await _portfolioService
                .GetTradeHistoryAsync(userId);

            return Ok(trades);
        }

        // Get total portfolio value
        [HttpGet("value")]
        public async Task<IActionResult> GetPortfolioValue()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var value = await _portfolioService
                .GetPortfolioValueAsync(userId);

            return Ok(new { portfolioValue = value });
        }

        // Get unrealized profit or loss
        [HttpGet("profit-loss")]
        public async Task<IActionResult> GetProfitLoss()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var profitLoss = await _portfolioService
                .GetProfitLossAsync(userId);

            return Ok(new { profitLoss = profitLoss });
        }
    }
}
