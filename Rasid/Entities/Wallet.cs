namespace Rasid.Entities
{
    public class Wallet
    {
        public Guid Id { get; private set; }

        public Guid UserId { get; private set; }

        public decimal Balance { get; private set; }

        public uint Version { get; private set; }

        private Wallet()
        {

        }

        public Wallet(Guid userId)
        {

            Id = Guid.NewGuid();

            UserId = userId;

        }
        public void Deposit(decimal amount)
        {
            EnsurePositive(amount);

            Balance += amount;

        }

        public void Withdraw(decimal amount)
        {
            EnsurePositive(amount);

            if (amount > Balance)
                throw new InvalidOperationException("Insufficient balance");
            Balance -= amount;
        }

        private static void EnsurePositive(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Argument must be positive");
        }

    }
}
