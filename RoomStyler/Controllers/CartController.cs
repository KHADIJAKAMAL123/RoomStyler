using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RoomStyler.DTOs;
using RoomStyler.Models;
using RoomStyler.Repositories.Interfaces;

namespace RoomStyler.Controllers
{
    public class CartController : Controller
    {
        private const string CartSessionKey = "CartSession";
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;

        public CartController(IProductRepository productRepository, IOrderRepository orderRepository)
        {
            _productRepository = productRepository;
            _orderRepository = orderRepository;
        }

        public IActionResult Index()
        {
            var cart = GetCartFromSession();
            ViewBag.TotalPrice = cart.Sum(item => item.Price * item.Quantity);
            return View(cart);
        }

        public async Task<IActionResult> AddToCart(string id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            var cart = GetCartFromSession();
            var existingItem = cart.FirstOrDefault(i => i.ProductId == id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItemDto
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = 1
                });
            }

            SaveCartToSession(cart);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult RemoveFromCart(string id)
        {
            var cart = GetCartFromSession();
            var itemToRemove = cart.FirstOrDefault(i => i.ProductId == id);

            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove);
                SaveCartToSession(cart);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutDto dto)
        {
            var cart = GetCartFromSession();
            if (cart.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Your cart is empty.");
                return RedirectToAction(nameof(Index));
            }

            string? userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            dto.Items = cart;
            dto.UserId = userId;

            if (!ModelState.IsValid)
            {
                ViewBag.TotalPrice = cart.Sum(item => item.Price * item.Quantity);
                return View("Index", cart);
            }

            var order = new Order
            {
                UserId = dto.UserId,
                CustomerName = dto.CustomerName,
                Address = dto.Address,
                Phone = dto.Phone,
                TotalPrice = cart.Sum(i => i.Price * i.Quantity),
                Status = "Pending",
                OrderDate = DateTime.UtcNow,
                Items = cart.Select(c => new OrderItem
                {
                    ProductId = c.ProductId,
                    ProductName = c.ProductName,
                    Quantity = c.Quantity,
                    Price = c.Price
                }).ToList()
            };

            await _orderRepository.CreateOrderAsync(order);

            // Clear session cart after successful order creation
            HttpContext.Session.Remove(CartSessionKey);

            return RedirectToAction("Confirmation", new { id = order.Id });
        }

        public IActionResult Confirmation(string id)
        {
            ViewBag.OrderId = id;
            return View();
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

        private void SaveCartToSession(List<CartItemDto> cart)
        {
            var sessionData = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CartSessionKey, sessionData);
        }
    }
}