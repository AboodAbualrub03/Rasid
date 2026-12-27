namespace Rasid.Entities
{
    public class IdempotencyRecord
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public Guid Key { get; private set; }
        public string ReceiverEmail { get; private set; } = string.Empty;
        public decimal Amount { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private IdempotencyRecord() { }

        public IdempotencyRecord(Guid userId, Guid key, string receiverEmail, decimal amount)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            Key = key;
            ReceiverEmail = receiverEmail;
            Amount = amount;
            CreatedAt = DateTime.UtcNow;
        }
    }
}