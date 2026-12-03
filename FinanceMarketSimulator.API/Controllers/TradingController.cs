using FinanceMarketSimulator.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FinanceMarketSimulator.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class TradingController : ControllerBase
    {
        private readonly TradingService _tradingService;

        public TradingController(TradingService tradingService)
        {
            _tradingService = tradingService;
        }

        // Buy an asset
        [HttpPost("buy")]
        public async Task<IActionResult> Buy(
            [FromBody] TradeRequest request)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _tradingService.BuyAssetAsync(
                userId,
                request.AssetId,
                request.Quantity);

            if (result != "Asset purchased successfully.")
            {
                return BadRequest(new { message = result });
            }

            return Ok(new { message = result });
        }

        // Sell an asset
        [HttpPost("sell")]
        public async Task<IActionResult> Sell(
            [FromBody] TradeRequest request)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _tradingService.SellAssetAsync(
                userId,
                request.AssetId,
                request.Quantity);

            if (result != "Asset sold successfully.")
            {
                return BadRequest(new { message = result });
            }

            return Ok(new { message = result });
        }
    }

    public class TradeRequest
    {
        public int AssetId { get; set; }

        public decimal Quantity { get; set; }
    }
}