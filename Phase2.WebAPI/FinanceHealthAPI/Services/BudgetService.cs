using FinanceHealthAPI.Models.Finance;
using FinanceHealthAPI.Repositories;

namespace FinanceHealthAPI.Services;

public class BudgetService
{
    private readonly IBudgetRepository _repo;
    public BudgetService(IBudgetRepository repo) => _repo = repo;

    public Task<List<Budget>> GetAllAsync() => _repo.GetAllAsync();
    public Task<List<Budget>> GetByUserIdAsync(Guid userId) => _repo.GetByUserIdAsync(userId);
    public Task<Budget?> GetByIdAsync(Guid id) => _repo.GetByIdAsync(id);

    public Task<Budget> CreateAsync(Guid userId, string category, decimal limit, DateTime month) =>
        _repo.CreateAsync(new Budget { UserId = userId, Category = category, LimitAmount = limit, Month = month });

    public async Task<bool> UpdateAsync(Guid id, decimal? limit, decimal? spent)
    {
        var budget = await _repo.GetByIdAsync(id);
        if (budget == null) return false;
        if (limit.HasValue) budget.LimitAmount = limit.Value;
        if (spent.HasValue) budget.SpentAmount = spent.Value;
        await _repo.SaveChangesAsync();
        return true;
    }

    public Task<bool> DeleteAsync(Guid id) => _repo.DeleteAsync(id);
}
