using RetroGamesStore.Models;

namespace RetroGamesStore.Repositories
{
    public static class ProductRepository
    {
        private static List<Product> _products = new List<Product>();

        static ProductRepository()
        {
            InitializeProducts();
        }

        private static void InitializeProducts()
        {
            _products = new List<Product>
            {
                new Product { Id = Guid.NewGuid(), Name = "Nintendo NES Classic", Price = 59.99m, StockQuantity = 5 },
                new Product { Id = Guid.NewGuid(), Name = "Sega Genesis Mini", Price = 79.99m, StockQuantity = 8 },
                new Product { Id = Guid.NewGuid(), Name = "Super Mario Bros. (NES)", Price = 44.99m, StockQuantity = 12 },
                new Product { Id = Guid.NewGuid(), Name = "The Legend of Zelda (NES)", Price = 49.99m, StockQuantity = 7 },
                new Product { Id = Guid.NewGuid(), Name = "Pac-Man Arcade Machine", Price = 299.99m, StockQuantity = 2 },
                new Product { Id = Guid.NewGuid(), Name = "Retro Gaming Controller", Price = 24.99m, StockQuantity = 15 },
                new Product { Id = Guid.NewGuid(), Name = "Atari 2600 Console", Price = 129.99m, StockQuantity = 4 },
                new Product { Id = Guid.NewGuid(), Name = "Game Boy Handheld", Price = 89.99m, StockQuantity = 6 },
                new Product { Id = Guid.NewGuid(), Name = "Sonic the Hedgehog (Genesis)", Price = 34.99m, StockQuantity = 9 },
                new Product { Id = Guid.NewGuid(), Name = "Retro Gaming T-Shirt", Price = 19.99m, StockQuantity = 0 }
            };
        }

        public static List<Product> GetAllProducts()
        {
            return _products;
        }

        public static Product GetProductById(Guid id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public static void UpdateStock(Guid productId, int quantityToDeduct)
        {
            var product = GetProductById(productId);
            if (product != null)
            {
                product.StockQuantity -= quantityToDeduct;
                if (product.StockQuantity < 0)
                    product.StockQuantity = 0;
            }
        }
    }
}