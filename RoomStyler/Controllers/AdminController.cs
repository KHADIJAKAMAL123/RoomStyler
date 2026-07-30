using Microsoft.AspNetCore.Mvc;
using RoomStyler.DTOs;
using RoomStyler.Models;
using RoomStyler.Repositories.Interfaces;

namespace RoomStyler.Controllers
{
    public class AdminController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;

        public AdminController(IProductRepository productRepository, IOrderRepository orderRepository)
        {
            _productRepository = productRepository;
            _orderRepository = orderRepository;
        }

        public async Task<IActionResult> Dashboard()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var products = await _productRepository.GetAllAsync();
            var orders = await _orderRepository.GetAllOrdersAsync();

            var productList = products.ToList();
            var orderList = orders.ToList();

            ViewBag.TotalProducts = productList.Count;
            ViewBag.ActiveProducts = productList.Count(p => p.Stock > 0);
            ViewBag.OutOfStockCount = productList.Count(p => p.Stock <= 0);
            ViewBag.TotalOrders = orderList.Count;
            ViewBag.TotalRevenue = orderList.Sum(o => o.TotalPrice);
            ViewBag.Orders = orderList;

            return View(productList);
        }

        [HttpGet]
        public IActionResult AddProduct()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(ProductCreateDto dto)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Category = dto.Category,
                StyleTag = dto.StyleTag,
                IsBestSeller = dto.IsBestSeller,
                ImageUrl = dto.ImageUrl,
                Stock = dto.Stock
            };

            await _productRepository.CreateAsync(product);

            return RedirectToAction(nameof(Dashboard));
        }

        [HttpGet]
        public async Task<IActionResult> EditProduct(string id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            var dto = new ProductCreateDto
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Category = product.Category,
                StyleTag = product.StyleTag,
                IsBestSeller = product.IsBestSeller,
                ImageUrl = product.ImageUrl,
                Stock = product.Stock
            };

            ViewBag.ProductId = product.Id;
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(string id, ProductCreateDto dto)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.ProductId = id;
                return View(dto);
            }

            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Category = dto.Category;
            product.StyleTag = dto.StyleTag;
            product.IsBestSeller = dto.IsBestSeller;
            product.ImageUrl = dto.ImageUrl;
            product.Stock = dto.Stock;

            await _productRepository.UpdateAsync(id, product);

            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStock(string id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var product = await _productRepository.GetByIdAsync(id);
            if (product != null)
            {
                product.Stock = product.Stock > 0 ? 0 : 10;
                await _productRepository.UpdateAsync(id, product);
            }

            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            await _productRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(string orderId, string status)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            await _orderRepository.UpdateStatusAsync(orderId, status);
            return RedirectToAction(nameof(Dashboard));
        }

        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return !string.IsNullOrEmpty(role) && role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
        }
    }
}