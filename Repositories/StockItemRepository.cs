using Microsoft.EntityFrameworkCore;
using WWI.WebAPI.Data;
using WWI.WebAPI.Models;
using WWI.WebAPI.Repositories.Interfaces;

namespace WWI.WebAPI.Repositories
{
    /// <summary>
    /// For managing StockItem data
    ///     Uses the Entity: StockItem
    /// Represents a product that the company buys or sells.
    /// </summary>

    public class StockItemRepository : IStockItemRepository
    {
        private readonly WideWorldContext _context;
        private readonly ILogger<StockItemRepository> _logger;

        public StockItemRepository(
            WideWorldContext context,
            ILogger<StockItemRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<StockItem>> GetAllStockItems()
        {
            return await _context.StockItems
                .Include(s => s.StockItemHolding)
                .OrderBy(s => s.StockItemId)
                .ToListAsync();
        }

        public async Task<List<StockItem>> SearchStockItems(string searchTerm)
        {
            return await _context.StockItems
                .Include(s => s.StockItemHolding)
                .Where(s =>
                    s.StockItemName.Contains(searchTerm) ||
                    s.StockItemId.ToString() == searchTerm)
                .OrderBy(s => s.StockItemId)
                .ToListAsync();
        }
    }
}
