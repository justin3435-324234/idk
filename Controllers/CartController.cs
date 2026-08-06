using Microsoft.AspNetCore.Mvc;
using RetroGamesStore.DTOs;
using RetroGamesStore.Models;
using RetroGamesStore.Repositories;

namespace RetroGamesStore.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            var cart = ShoppingCartRepository.GetActiveCart();
            return View(cart);
        }

        [HttpPost]
        public IActionResult AddToCart(AddToCartDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var products = ProductRepository.GetAllProducts();
                TempData["Error"] = "Invalid input. Please try again.";
                return RedirectToAction("Index", "Product");
            }

            var product = ProductRepository.GetProductById(dto.ProductId);

            if (product == null)
            {
                TempData["Error"] = "Product not found.";
                return RedirectToAction("Index", "Product");
            }

            if (dto.Quantity > product.StockQuantity)
            {
                TempData["Error"] = $"Cannot add {dto.Quantity} units. Only {product.StockQuantity} available in stock.";
                return RedirectToAction("Index", "Product");
            }

            var cartItem = new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = dto.Quantity,
                UnitPrice = product.Price
            };

            ShoppingCartRepository.AddToCart(cartItem);
            TempData["Success"] = $"{product.Name} added to cart!";
            return RedirectToAction("Index", "Product");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(UpdateCartDTO dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid quantity.";
                return RedirectToAction("Index");
            }

            var product = ProductRepository.GetProductById(dto.ProductId);

            if (product == null)
            {
                TempData["Error"] = "Product not found.";
                return RedirectToAction("Index");
            }

            if (dto.Quantity > product.StockQuantity)
            {
                TempData["Error"] = $"Cannot update to {dto.Quantity} units. Only {product.StockQuantity} available in stock.";
                return RedirectToAction("Index");
            }

            ShoppingCartRepository.UpdateCartItem(dto.ProductId, dto.Quantity);
            TempData["Success"] = "Quantity updated.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RemoveItem(Guid productId)
        {
            ShoppingCartRepository.RemoveFromCart(productId);
            TempData["Success"] = "Item removed from cart.";
            return RedirectToAction("Index");
        }
    }
}