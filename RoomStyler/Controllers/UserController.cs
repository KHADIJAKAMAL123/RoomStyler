using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RoomStyler.DTOs;
using RoomStyler.Repositories.Interfaces;

namespace RoomStyler.Controllers
{
    public class UserController : Controller
    {
        private const string CartSessionKey = "CartSession";
        private readonly IUserRepository _userRepository;
        private readonly IOrderRepository _orderRepository;

        public UserController(IUserRepository userRepository, IOrderRepository orderRepository)
        {
            _userRepository = userRepository;
            _orderRepository = orderRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            string? userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Account");
            }

            var userOrders = await _orderRepository.GetOrdersByUserIdAsync(userId);
            var cartItems = GetCartFromSession();

            var viewModel = new UserDashboardViewModel
            {
                UserId = user.Id,
                UserName = user.Name,
                UserEmail = user.Email,
                UserRole = user.Role,
                ActiveCartItems = cartItems,
                OrderHistory = userOrders.OrderByDescending(o => o.OrderDate).ToList()
            };

            return View(viewModel);
        }

        private List<CartItemDto> GetCartFromSession()
        {
            var sessionData = HttpContext.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(sessionData))
            {
                return new List<CartItemDto>();
            }

            return JsonSerializer.Deserialize<List<CartItemDto>>(sessionData) ?? new List<CartItemDto>();
        }
    }
}