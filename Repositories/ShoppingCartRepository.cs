using RetroGamesStore.Models;

namespace RetroGamesStore.Repositories
{
    public static class ShoppingCartRepository
    {
        private static ShoppingCart _activeCart = new ShoppingCart();

        public static ShoppingCart GetActiveCart()
        {
            return _activeCart;
        }

        public static void AddToCart(CartItem item)
        {
            _activeCart.AddItem(item);
        }

        public static void UpdateCartItem(Guid productId, int quantity)
        {
            _activeCart.UpdateItemQuantity(productId, quantity);
        }

        public static void RemoveFromCart(Guid productId)
        {
            _activeCart.RemoveItem(productId);
        }

        public static void ClearCart()
        {
            _activeCart.Clear();
        }

        public static void ResetCart()
        {
            _activeCart = new ShoppingCart();
        }
    }
}