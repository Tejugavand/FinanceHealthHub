using FinanceHealthAPI.Models.Goals;
using FinanceHealthAPI.Repositories;

namespace FinanceHealthAPI.Services;

public class GoalService
{
    private readonly IGoalRepository _repo;
    public GoalService(IGoalRepository repo) => _repo = repo;

    public Task<List<Goal>> GetAllAsync() => _repo.GetAllAsync();
    public Task<List<Goal>> GetByUserIdAsync(Guid userId) => _repo.GetByUserIdAsync(userId);
    public Task<Goal?> GetByIdAsync(Guid id) => _repo.GetByIdAsync(id);

    public Task<Goal> CreateAsync(Goal goal) => _repo.CreateAsync(goal);

    public async Task<bool> UpdateAsync(Guid id, string? title, string? description, decimal? currentValue, DateTime? deadline)
    {
        var goal = await _repo.GetByIdAsync(id);
        if (goal == null) return false;
        if (title != null) goal.Title = title;
        if (description != null) goal.Description = description;
        if (currentValue.HasValue) goal.CurrentValue = currentValue.Value;
        if (deadline.HasValue) goal.Deadline = deadline.Value;
        await _repo.SaveChangesAsync();
        return true;
    }

    public Task<bool> DeleteAsync(Guid id) => _repo.DeleteAsync(id);
}
