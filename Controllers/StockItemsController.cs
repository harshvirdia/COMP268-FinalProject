using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WWI.WebAPI.Services;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockItemsController : ControllerBase
    {
        private readonly IStockItemService _stockItemService;
        private readonly ILogger<StockItemsController> _logger;

        public StockItemsController(
            IStockItemService service,
            ILogger<StockItemsController> logger)
        {
            _stockItemService = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStockItems()
        {
            var stockItems = await _stockItemService.GetAllStockItems();

            var result = stockItems.Select(item => new
            {
                item.StockItemId,
                item.StockItemName,
                QuantityOnHand = item.StockItemHolding?.QuantityOnHand ?? 0
            });

            return Ok(result);
        }

        [HttpGet("search/{searchTerm}")]
        public async Task<IActionResult> SearchStockItems(string searchTerm)
        {
            var stockItems = await _stockItemService.SearchStockItems(searchTerm);

            var result = stockItems.Select(item => new
            {
                item.StockItemId,
                item.StockItemName,
                QuantityOnHand = item.StockItemHolding?.QuantityOnHand ?? 0
            });

            return Ok(result);
        }
    }
}

