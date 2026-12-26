namespace Rasid.Entities
{
    public class User
    {
        public Guid Id { get; private set; }

        public string FullName { get; private set; } = string.Empty;

        public string Email { get; private set; } = string.Empty;

        public string PasswordHash { get; private set; } = string.Empty;

        public DateTime CreatedAt { get; private set; }

        public Wallet Wallet { get; private set; } = null!;

        private User() { }

        public User(string fullName,string email,string passwordHash)
        {
            Id = Guid.NewGuid();
            FullName = fullName.Trim();
            Email = email.Trim().ToLowerInvariant();
            PasswordHash = passwordHash;
            CreatedAt = DateTime.UtcNow;
            Wallet =  new Wallet(Id);
        }


    }
}
