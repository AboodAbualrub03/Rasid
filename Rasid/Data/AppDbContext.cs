using Microsoft.EntityFrameworkCore;
using Rasid.Entities;

namespace Rasid.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.FullName).HasMaxLength(100);
            user.Property(u => u.Email).HasMaxLength(256);
            user.HasIndex(u => u.Email).IsUnique();
            user.HasOne(u => u.Wallet).WithOne().HasForeignKey<Wallet>(w => w.UserId);
        });

        modelBuilder.Entity<Wallet>(wallet =>
        {
            wallet.Property(w => w.Balance).HasPrecision(18, 3); 
            wallet.Property(w => w.Version).IsRowVersion();
            wallet.ToTable(t => t.HasCheckConstraint("CK_Wallets_Balance", "\"Balance\" >= 0"));



        });


        modelBuilder.Entity<Transaction>(transaction =>
        {
            transaction.Property(t => t.Amount).HasPrecision(18, 3);
            transaction.HasOne<Wallet>().WithMany().HasForeignKey(t => t.WalletId);
        });

        modelBuilder.Entity<IdempotencyRecord>(record =>
        {
            record.Property(r => r.ReceiverEmail).HasMaxLength(256);
            record.Property(r => r.Amount).HasPrecision(18, 3);
            record.HasIndex(r => new { r.UserId, r.Key }).IsUnique();
        });
    }
}