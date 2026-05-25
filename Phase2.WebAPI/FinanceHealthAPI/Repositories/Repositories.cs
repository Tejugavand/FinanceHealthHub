using FinanceHealthAPI.Data;
using FinanceHealthAPI.Models.Finance;
using FinanceHealthAPI.Models.Goals;
using FinanceHealthAPI.Models.Health;
using FinanceHealthAPI.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace FinanceHealthAPI.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    public UserRepository(AppDbContext db) => _db = db;

    public Task<List<User>> GetAllAsync() => _db.Users.ToListAsync();
    public Task<User?> GetByIdAsync(Guid id) => _db.Users.Include(u => u.Accounts).Include(u => u.Goals).FirstOrDefaultAsync(u => u.Id == id);
    public Task<User?> GetByEmailAsync(string email) => _db.Users.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<User> CreateAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return false;
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return true;
    }
}

public class AccountRepository : IAccountRepository
{
    private readonly AppDbContext _db;
    public AccountRepository(AppDbContext db) => _db = db;

    public Task<List<Account>> GetAllAsync() => _db.Accounts.Include(a => a.Transactions).ToListAsync();
    public Task<List<Account>> GetByUserIdAsync(Guid userId) => _db.Accounts.Where(a => a.UserId == userId).ToListAsync();
    public Task<Account?> GetByIdAsync(Guid id) => _db.Accounts.Include(a => a.Transactions).FirstOrDefaultAsync(a => a.Id == id);

    public async Task<Account> CreateAsync(Account account)
    {
        _db.Accounts.Add(account);
        await _db.SaveChangesAsync();
        return account;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var account = await _db.Accounts.FindAsync(id);
        if (account == null) return false;
        _db.Accounts.Remove(account);
        await _db.SaveChangesAsync();
        return true;
    }

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}

public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _db;
    public TransactionRepository(AppDbContext db) => _db = db;

    public Task<List<Transaction>> GetByAccountIdAsync(Guid accountId) =>
        _db.Transactions.Where(t => t.AccountId == accountId).OrderByDescending(t => t.CreatedAt).ToListAsync();

    public async Task<Transaction> CreateAsync(Transaction transaction)
    {
        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();
        return transaction;
    }
}

public class BudgetRepository : IBudgetRepository
{
    private readonly AppDbContext _db;
    public BudgetRepository(AppDbContext db) => _db = db;

    public Task<List<Budget>> GetAllAsync() => _db.Budgets.ToListAsync();
    public Task<List<Budget>> GetByUserIdAsync(Guid userId) => _db.Budgets.Where(b => b.UserId == userId).ToListAsync();
    public Task<Budget?> GetByIdAsync(Guid id) => _db.Budgets.FindAsync(id).AsTask();

    public async Task<Budget> CreateAsync(Budget budget)
    {
        _db.Budgets.Add(budget);
        await _db.SaveChangesAsync();
        return budget;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var budget = await _db.Budgets.FindAsync(id);
        if (budget == null) return false;
        _db.Budgets.Remove(budget);
        await _db.SaveChangesAsync();
        return true;
    }

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}

public class GoalRepository : IGoalRepository
{
    private readonly AppDbContext _db;
    public GoalRepository(AppDbContext db) => _db = db;

    public Task<List<Goal>> GetAllAsync() => _db.Goals.ToListAsync();
    public Task<List<Goal>> GetByUserIdAsync(Guid userId) => _db.Goals.Where(g => g.UserId == userId).ToListAsync();
    public Task<Goal?> GetByIdAsync(Guid id) => _db.Goals.FindAsync(id).AsTask();

    public async Task<Goal> CreateAsync(Goal goal)
    {
        _db.Goals.Add(goal);
        await _db.SaveChangesAsync();
        return goal;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var goal = await _db.Goals.FindAsync(id);
        if (goal == null) return false;
        _db.Goals.Remove(goal);
        await _db.SaveChangesAsync();
        return true;
    }

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}

public class HealthLogRepository : IHealthLogRepository
{
    private readonly AppDbContext _db;
    public HealthLogRepository(AppDbContext db) => _db = db;

    public Task<List<HealthLog>> GetAllAsync() => _db.HealthLogs.ToListAsync();
    public Task<List<HealthLog>> GetByUserIdAsync(Guid userId) => _db.HealthLogs.Where(h => h.UserId == userId).OrderByDescending(h => h.Date).ToListAsync();
    public Task<HealthLog?> GetByIdAsync(Guid id) => _db.HealthLogs.FindAsync(id).AsTask();

    public async Task<HealthLog> CreateAsync(HealthLog log)
    {
        _db.HealthLogs.Add(log);
        await _db.SaveChangesAsync();
        return log;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var log = await _db.HealthLogs.FindAsync(id);
        if (log == null) return false;
        _db.HealthLogs.Remove(log);
        await _db.SaveChangesAsync();
        return true;
    }

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
