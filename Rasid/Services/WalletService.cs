using Microsoft.EntityFrameworkCore;
using Rasid.Data;
using Rasid.DTOs;
using Rasid.Entities;

namespace Rasid.Services
{
    public class WalletService
    {
        private readonly AppDbContext _db;

        public WalletService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<WalletResponse?> DepositAsync(Guid userId, decimal amount)
        {
            Wallet? wallet = await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);
            if (wallet == null)
            {
                return null;
            }

            wallet.Deposit(amount);

            Transaction transaction = new Transaction(wallet.Id,
                TransactionType.Deposit,
                TransactionDirection.In,
                amount);
            _db.Transactions.Add(transaction);

            await _db.SaveChangesAsync();

            WalletResponse response = new WalletResponse();
            response.WalletId = wallet.Id;
            response.Balance = wallet.Balance;
            return response;
        }
        public async Task<TransferResult> TransferAsync(Guid senderUserId, Guid key, string receiverEmail, decimal amount)
        {
            string email = receiverEmail.Trim().ToLowerInvariant();

            IdempotencyRecord? record = await _db.IdempotencyRecords
                .FirstOrDefaultAsync(r => r.UserId == senderUserId && r.Key == key);
            if (record != null)
            {
                if (record.ReceiverEmail != email || record.Amount != amount)
                {
                    return TransferResult.KeyReused;
                }

                return TransferResult.Success;
            }

            Wallet? senderWallet = await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == senderUserId);
            if (senderWallet == null)
            {
                return TransferResult.SenderNotFound;
            }

            User? receiver = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (receiver == null)
            {
                return TransferResult.ReceiverNotFound;
            }

            if (receiver.Id == senderUserId)
            {
                return TransferResult.SameWallet;
            }

            Wallet? receiverWallet = await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == receiver.Id);
            if (receiverWallet == null)
            {
                return TransferResult.ReceiverNotFound;
            }

            if (senderWallet.Balance < amount)
            {
                return TransferResult.InsufficientBalance;
            }

            senderWallet.Withdraw(amount);
            receiverWallet.Deposit(amount);

            _db.Transactions.Add(new Transaction(senderWallet.Id, TransactionType.Transfer, TransactionDirection.Out, amount));
            _db.Transactions.Add(new Transaction(receiverWallet.Id, TransactionType.Transfer, TransactionDirection.In, amount));
            _db.IdempotencyRecords.Add(new IdempotencyRecord(senderUserId, key, email, amount));

            await _db.SaveChangesAsync();

            return TransferResult.Success;
        }
        public async Task<List<TransactionResponse>> GetTransactionsAsync(Guid userId, int page)
        {
            int pageSize = 10;

            Wallet? wallet = await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);
            if (wallet == null)
            {
                return new List<TransactionResponse>();
            }

            List<Transaction> transactions = await _db.Transactions
                .AsNoTracking()
                .Where(t => t.WalletId == wallet.Id)
                .OrderByDescending(t => t.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            List<TransactionResponse> response = new List<TransactionResponse>();
            foreach (Transaction transaction in transactions)
            {
                TransactionResponse item = new TransactionResponse();
                item.Id = transaction.Id;
                item.Type = transaction.Type.ToString();
                item.Direction = transaction.Direction.ToString();
                item.Amount = transaction.Amount;
                item.CreatedAt = transaction.CreatedAt;
                response.Add(item);
            }

            return response;
        }
    }
}