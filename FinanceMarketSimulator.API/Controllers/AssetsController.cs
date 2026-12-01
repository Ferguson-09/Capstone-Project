using FinanceMarketSimulator.DAL.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceMarketSimulator.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssetsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AssetsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all active assets
        [HttpGet]
        public async Task<IActionResult> GetAssets()
        {
            var assets = await _context.Assets
                .Where(a => a.IsActive)
                .OrderBy(a => a.Name)
                .ToListAsync();

            return Ok(assets);
        }

        // Get a specific asset by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAssetById(int id)
        {
            var asset = await _context.Assets
                .FirstOrDefaultAsync(a =>
                    a.Id == id && a.IsActive);

            if (asset == null)
            {
                return NotFound("Asset not found.");
            }
            return Ok(asset);
        }
    }
}
