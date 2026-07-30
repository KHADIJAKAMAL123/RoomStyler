using RoomStyler.Models;

namespace RoomStyler.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task CreateOrderAsync(Order order);
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(string userId);
        Task<IEnumerable<Order>> GetAllOrdersAsync();
        Task<bool> UpdateStatusAsync(string orderId, string status);
    }
}