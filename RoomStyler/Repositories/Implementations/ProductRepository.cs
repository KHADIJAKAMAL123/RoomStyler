using MongoDB.Driver;
using RoomStyler.Data;
using RoomStyler.Models;
using RoomStyler.Repositories.Interfaces;

namespace RoomStyler.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly IMongoCollection<Product> _products;

        public ProductRepository(MongoDbContext context)
        {
            _products = context.Products;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _products
                .Find(_ => true)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(string id)
        {
            return await _products
                .Find(p => p.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Product>> GetBestSellersAsync()
        {
            return await _products
                .Find(p => p.IsBestSeller)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetFilteredAsync(string? category, string? style)
        {
            var builder = Builders<Product>.Filter;
            var filter = builder.Empty;

            if (!string.IsNullOrWhiteSpace(category))
            {
                filter &= builder.Eq(p => p.Category, category);
            }

            if (!string.IsNullOrWhiteSpace(style))
            {
                filter &= builder.Eq(p => p.StyleTag, style);
            }

            return await _products
                .Find(filter)
                .ToListAsync();
        }

        public async Task CreateAsync(Product product)
        {
            await _products.InsertOneAsync(product);
        }

        public async Task<bool> UpdateAsync(Product product)
        {
            var filter = Builders<Product>.Filter.Eq(p => p.Id, product.Id);
            var result = await _products.ReplaceOneAsync(filter, product);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var result = await _products.DeleteOneAsync(p => p.Id == id);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }

        public async Task<bool> ToggleStockStatusAsync(string id, bool isOutOfStock)
        {
            var filter = Builders<Product>.Filter.Eq(p => p.Id, id);
            var update = Builders<Product>.Update.Set(p => p.IsOutOfStock, isOutOfStock);

            var result = await _products.UpdateOneAsync(filter, update);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }
    }
}