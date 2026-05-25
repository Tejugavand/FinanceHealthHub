using FinanceHealthAPI.Models.Finance;
using FinanceHealthAPI.Models.Goals;
using FinanceHealthAPI.Models.Health;
using FinanceHealthAPI.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace FinanceHealthAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<Goal> Goals => Set<Goal>();
    public DbSet<HealthLog> HealthLogs => Set<HealthLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.Email).IsRequired().HasMaxLength(200);
            e.Property(u => u.FullName).IsRequired().HasMaxLength(100);
            e.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Account>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.Balance).HasColumnType("decimal(18,2)");
            e.Property(a => a.AccountNumber).IsRequired().HasMaxLength(20);
            e.HasIndex(a => a.AccountNumber).IsUnique();
            e.HasOne(a => a.User)
             .WithMany(u => u.Accounts)
             .HasForeignKey(a => a.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Transaction>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Amount).HasColumnType("decimal(18,2)");
            e.HasOne(t => t.Account)
             .WithMany(a => a.Transactions)
             .HasForeignKey(t => t.AccountId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Budget>(e =>
        {
            e.HasKey(b => b.Id);
            e.Property(b => b.LimitAmount).HasColumnType("decimal(18,2)");
            e.Property(b => b.SpentAmount).HasColumnType("decimal(18,2)");
            e.Ignore(b => b.Remaining);
            e.Ignore(b => b.IsExceeded);
            e.HasOne(b => b.User)
             .WithMany(u => u.Budgets)
             .HasForeignKey(b => b.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Goal>(e =>
        {
            e.HasKey(g => g.Id);
            e.Property(g => g.TargetValue).HasColumnType("decimal(18,2)");
            e.Property(g => g.CurrentValue).HasColumnType("decimal(18,2)");
            e.Ignore(g => g.IsCompleted);
            e.Ignore(g => g.ProgressPercent);
            e.HasOne(g => g.User)
             .WithMany(u => u.Goals)
             .HasForeignKey(g => g.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HealthLog>(e =>
        {
            e.HasKey(h => h.Id);
            e.HasOne(h => h.User)
             .WithMany(u => u.HealthLogs)
             .HasForeignKey(h => h.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
