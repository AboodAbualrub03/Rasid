using System.ComponentModel.DataAnnotations;

namespace Rasid.DTOs
{
    public class WalletResponse
    {
        public Guid WalletId { get; set; }
        public decimal Balance { get; set; }
    }

    public class DepositRequest : IValidatableObject
    {
        public decimal Amount { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Amount <= 0 || Amount > 10000)
            {
                yield return new ValidationResult("Amount must be between 0.001 and 10000.");
            }

            if (decimal.Round(Amount, 3) != Amount)
            {
                yield return new ValidationResult("Amount can have at most 3 decimal places.");
            }
        }
    }
    public class TransferRequest : IValidatableObject
    {
        [Required, EmailAddress]
        public string ReceiverEmail { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Amount <= 0 || Amount > 10000)
            {
                yield return new ValidationResult("Amount must be between 0.001 and 10000.");
            }

            if (decimal.Round(Amount, 3) != Amount)
            {
                yield return new ValidationResult("Amount can have at most 3 decimal places.");
            }
        }

    }
    public enum TransferResult
    {
        Success,
        SenderNotFound,
        ReceiverNotFound,
        SameWallet,
        InsufficientBalance,
        KeyReused
    }

    public class TransactionResponse
    {
        public Guid Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Direction { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}