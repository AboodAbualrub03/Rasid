using System.ComponentModel.DataAnnotations;

namespace Rasid.DTOs
{
    public class RegisterRequest
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(8), MaxLength(100)]
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterResponse
    {
        public Guid UserId { get; set; }
        public Guid WalletId { get; set; }
        public string Email { get; set; }

        public RegisterResponse(Guid userId, Guid walletId, string email)
        {
            UserId = userId;
            WalletId = walletId;
            Email = email;
        }
    }
}