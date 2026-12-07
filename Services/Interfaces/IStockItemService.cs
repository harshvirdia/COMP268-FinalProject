using WWI.WebAPI.Models;

namespace WWI.WebAPI.Services.Interfaces
{
    public interface IStockItemService
    {
        Task<List<StockItem>> GetAllStockItems();
        Task<List<StockItem>> SearchStockItems(string searchTerm);
    }
}
