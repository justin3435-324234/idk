namespace RetroGamesStore.Models
{
    public class Transaction
    {
        public Guid TransactionId { get; set; }
        public DateTime Date { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public decimal TotalAmount { get; set; }
        public List<CartItem> PurchasedItems { get; set; } = new List<CartItem>();

        public Transaction()
        {
            TransactionId = Guid.NewGuid();
            Date = DateTime.Now;
        }
    }
}