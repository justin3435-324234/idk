using Microsoft.AspNetCore.Mvc;
using RetroGamesStore.DTOs;
using RetroGamesStore.Models;
using RetroGamesStore.Repositories;

namespace RetroGamesStore.Controllers
{
    public class CheckoutController : Controller
    {
        public IActionResult Checkout()
        {
            var cart = ShoppingCartRepository.GetActiveCart();
            
            if (cart.Items.Count == 0)
            {
                TempData["Error"] = "Your cart is empty. Please add items before checkout.";
                return RedirectToAction("Index", "Product");
            }

            var dto = new CheckoutFormDTO();
            return View(dto);
        }

        [HttpPost]
        public IActionResult ProcessPayment(CheckoutFormDTO dto)
        {
            var cart = ShoppingCartRepository.GetActiveCart();

            if (cart.Items.Count == 0)
            {
                TempData["Error"] = "Your cart is empty. Cannot process payment.";
                return RedirectToAction("Index", "Cart");
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fill in all required fields correctly.";
                return View("Checkout", dto);
            }

            // Create transaction
            var transaction = new Transaction
            {
                CustomerName = dto.CustomerName,
                CustomerEmail = dto.CustomerEmail,
                TotalAmount = cart.GrandTotal,
                PurchasedItems = new List<CartItem>(cart.Items)
            };

            // Deduct stock from products
            foreach (var item in cart.Items)
            {
                ProductRepository.UpdateStock(item.ProductId, item.Quantity);
            }

            // Save transaction
            TransactionRepository.SaveTransaction(transaction);

            // Clear cart
            ShoppingCartRepository.ClearCart();

            // Redirect to confirmation
            return RedirectToAction("Confirmation", new { transactionId = transaction.TransactionId });
        }

        public IActionResult Confirmation(Guid transactionId)
        {
            var transaction = TransactionRepository.GetTransactionById(transactionId);

            if (transaction == null)
            {
                TempData["Error"] = "Transaction not found.";
                return RedirectToAction("TransactionHistory");
            }

            return View(transaction);
        }

        public IActionResult TransactionHistory()
        {
            var transactions = TransactionRepository.GetAllTransactions();
            return View(transactions);
        }

        public IActionResult TransactionDetails(Guid transactionId)
        {
            var transaction = TransactionRepository.GetTransactionById(transactionId);

            if (transaction == null)
            {
                TempData["Error"] = "Transaction not found.";
                return RedirectToAction("TransactionHistory");
            }

            return View(transaction);
        }
    }
}