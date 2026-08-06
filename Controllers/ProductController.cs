using Microsoft.AspNetCore.Mvc;
using RetroGamesStore.DTOs;
using RetroGamesStore.Models;
using RetroGamesStore.Repositories;

namespace RetroGamesStore.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            var products = ProductRepository.GetAllProducts();
            return View(products);
        }
    }
}