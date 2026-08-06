using RetroGamesStore.Models;

namespace RetroGamesStore.Repositories
{
    public static class TransactionRepository
    {
        private static List<Transaction> _transactions = new List<Transaction>();

        public static List<Transaction> GetAllTransactions()
        {
            return _transactions.OrderByDescending(t => t.Date).ToList();
        }

        public static Transaction GetTransactionById(Guid id)
        {
            return _transactions.FirstOrDefault(t => t.TransactionId == id);
        }

        public static void SaveTransaction(Transaction transaction)
        {
            _transactions.Add(transaction);
        }
    }
}