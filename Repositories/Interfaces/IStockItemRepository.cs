using WWI.WebAPI.Models;

namespace WWI.WebAPI.Repositories.Interfaces
{
    public interface IStockItemRepository
    {
        Task<List<StockItem>> GetAllStockItems();
        Task<List<StockItem>> SearchStockItems(string searchTerm);
    }
}
