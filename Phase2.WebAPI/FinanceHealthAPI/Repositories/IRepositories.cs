using FinanceHealthAPI.Models.Finance;
using FinanceHealthAPI.Models.Goals;
using FinanceHealthAPI.Models.Health;
using FinanceHealthAPI.Models.Users;

namespace FinanceHealthAPI.Repositories;

public interface IUserRepository
{
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByEmailAsync(string email);
    Task<User> CreateAsync(User user);
    Task<bool> DeleteAsync(Guid id);
}

public interface IAccountRepository
{
    Task<List<Account>> GetAllAsync();
    Task<List<Account>> GetByUserIdAsync(Guid userId);
    Task<Account?> GetByIdAsync(Guid id);
    Task<Account> CreateAsync(Account account);
    Task<bool> DeleteAsync(Guid id);
    Task SaveChangesAsync();
}

public interface ITransactionRepository
{
    Task<List<Transaction>> GetByAccountIdAsync(Guid accountId);
    Task<Transaction> CreateAsync(Transaction transaction);
}

public interface IBudgetRepository
{
    Task<List<Budget>> GetAllAsync();
    Task<List<Budget>> GetByUserIdAsync(Guid userId);
    Task<Budget?> GetByIdAsync(Guid id);
    Task<Budget> CreateAsync(Budget budget);
    Task<bool> DeleteAsync(Guid id);
    Task SaveChangesAsync();
}

public interface IGoalRepository
{
    Task<List<Goal>> GetAllAsync();
    Task<List<Goal>> GetByUserIdAsync(Guid userId);
    Task<Goal?> GetByIdAsync(Guid id);
    Task<Goal> CreateAsync(Goal goal);
    Task<bool> DeleteAsync(Guid id);
    Task SaveChangesAsync();
}

public interface IHealthLogRepository
{
    Task<List<HealthLog>> GetAllAsync();
    Task<List<HealthLog>> GetByUserIdAsync(Guid userId);
    Task<HealthLog?> GetByIdAsync(Guid id);
    Task<HealthLog> CreateAsync(HealthLog log);
    Task<bool> DeleteAsync(Guid id);
    Task SaveChangesAsync();
}
