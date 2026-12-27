namespace Rasid.Entities
{
    public enum TransactionType
    {
        Deposit,
        Withdraw,
        Transfer
    }

    public enum TransactionDirection
    {
        In,
        Out
    }

    public class Transaction
    {
        public Guid Id { get; private set; }
        public Guid WalletId { get; private set; }
        public TransactionType Type { get; private set; }
        public TransactionDirection Direction { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private Transaction() { } // for EF Core

        public Transaction(Guid walletId, TransactionType type, TransactionDirection direction, decimal amount)
        {
            Id = Guid.NewGuid();
            WalletId = walletId;
            Type = type;
            Direction = direction;
            Amount = amount;
            CreatedAt = DateTime.UtcNow;
        }
    }
}