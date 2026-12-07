using WWI.WebAPI.Models;
using WWI.WebAPI.Repositories.Interfaces;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Services
{
    //This services invoices the StockItem Repository which represents an item of stock, details like SKU, name, unit price, packaging, supplier, etc. 
    public class StockItemService : IStockItemService
    {
        private readonly IStockItemRepository _stockItemRepo;
        private readonly ILogger<StockItemService> _logger;

        public StockItemService(
            IStockItemRepository repo,
            ILogger<StockItemService> logger)
        {
            _stockItemRepo = repo;
            _logger = logger;
        }

        public async Task<List<StockItem>> GetAllStockItems()
        {
            return await _stockItemRepo.GetAllStockItems();
        }

        public async Task<List<StockItem>> SearchStockItems(string searchTerm)
        {
            return await _stockItemRepo.SearchStockItems(searchTerm);
        }
    }
}
