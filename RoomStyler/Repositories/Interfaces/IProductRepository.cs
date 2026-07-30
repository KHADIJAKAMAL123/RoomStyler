using RoomStyler.Models;

namespace RoomStyler.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(string id);
        Task<IEnumerable<Product>> GetBestSellersAsync();
        Task<IEnumerable<Product>> GetFilteredAsync(string? category, string? style);
        Task CreateAsync(Product product);
        Task<bool> UpdateAsync(Product product);
        Task<bool> DeleteAsync(string id);
        Task<bool> ToggleStockStatusAsync(string id, bool isOutOfStock);
    }
}