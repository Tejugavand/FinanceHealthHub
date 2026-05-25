using FinanceHealthAPI.Models.Finance;
using FinanceHealthAPI.Repositories;

namespace FinanceHealthAPI.Services;

public class AccountService
{
    private readonly IAccountRepository _repo;

    public AccountService(IAccountRepository repo) => _repo = repo;

    public Task<List<Account>> GetAllAsync() => _repo.GetAllAsync();
    public Task<List<Account>> GetByUserIdAsync(Guid userId) => _repo.GetByUserIdAsync(userId);
    public Task<Account?> GetByIdAsync(Guid id) => _repo.GetByIdAsync(id);

    public Task<Account> CreateAsync(string ownerName, Guid userId)
    {
        var account = new Account
        {
            UserId = userId,
            OwnerName = ownerName,
            AccountNumber = "ACC" + Random.Shared.Next(10000, 99999)
        };
        return _repo.CreateAsync(account);
    }

    public Task<bool> DeleteAsync(Guid id) => _repo.DeleteAsync(id);
}
