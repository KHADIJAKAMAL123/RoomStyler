using MongoDB.Driver;
using RoomStyler.Data;
using RoomStyler.Models;
using RoomStyler.Repositories.Interfaces;

namespace RoomStyler.Repositories.Implementations
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IMongoCollection<Order> _orders;

        public OrderRepository(MongoDbContext context)
        {
            _orders = context.Orders;
        }

        public async Task CreateOrderAsync(Order order)
        {
            await _orders.InsertOneAsync(order);
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(string userId)
        {
            return await _orders
                .Find(o => o.UserId == userId)
                .SortByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await _orders
                .Find(_ => true)
                .SortByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<bool> UpdateStatusAsync(string orderId, string status)
        {
            var filter = Builders<Order>.Filter.Eq(o => o.Id, orderId);
            var update = Builders<Order>.Update.Set(o => o.Status, status);

            var result = await _orders.UpdateOneAsync(filter, update);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }
    }
}