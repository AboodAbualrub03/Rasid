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

            Transaction transaction = new Transaction(
                wallet.Id, 
                TransactionType.Deposit,
                amount);
            _db.Transactions.Add(transaction);

            await _db.SaveChangesAsync();

            WalletResponse response = new WalletResponse();
            response.WalletId = wallet.Id;
            response.Balance = wallet.Balance;
            return response;
        }
    }
}