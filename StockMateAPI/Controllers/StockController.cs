using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockMateAPI.DTOs;
using StockMateAPI.Services;

namespace StockMateAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StockController : ControllerBase
    {
        private readonly IStockService _stock;
        public StockController(IStockService stock) => _stock = stock;

        [HttpPost("transaction")]
        public async Task<IActionResult> ProcessTransaction([FromBody] StockTransactionRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var result = await _stock.ProcessTransactionAsync(request, userId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
            catch (Exception ex) { return StatusCode(500, new { message = ex.Message }); }
        }

        [HttpGet]
        public async Task<IActionResult> GetTransactions([FromQuery] int? productId, [FromQuery] int? days)
        {
            var list = await _stock.GetTransactionsAsync(productId, days);
            return Ok(list);
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var stats = await _stock.GetDashboardStatsAsync();
            return Ok(stats);
        }
    }
}
