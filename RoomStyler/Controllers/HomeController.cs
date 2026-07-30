using Microsoft.AspNetCore.Mvc;
using RoomStyler.Repositories.Interfaces;

namespace RoomStyler.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductRepository _productRepository;

        public HomeController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IActionResult> Index()
        {
            var bestSellers = await _productRepository.GetBestSellersAsync();
            return View(bestSellers);
        }

        public async Task<IActionResult> Products(string? category, string? style)
        {
            var products = await _productRepository.GetFilteredAsync(category, style);
            ViewBag.CurrentCategory = category;
            ViewBag.CurrentStyle = style;
            return View(products);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}