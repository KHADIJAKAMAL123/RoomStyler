using RoomStyler.Models;

namespace RoomStyler.DTOs
{
    public class UserDashboardViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;

        public List<CartItemDto> ActiveCartItems { get; set; } = new List<CartItemDto>();
        public List<Order> OrderHistory { get; set; } = new List<Order>();

        public decimal CartTotal => ActiveCartItems.Sum(item => item.Price * item.Quantity);
    }
}