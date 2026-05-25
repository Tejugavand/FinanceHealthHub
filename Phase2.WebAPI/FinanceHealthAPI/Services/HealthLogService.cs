using FinanceHealthAPI.Models.Health;
using FinanceHealthAPI.Repositories;

namespace FinanceHealthAPI.Services;

public class HealthLogService
{
    private readonly IHealthLogRepository _repo;
    public HealthLogService(IHealthLogRepository repo) => _repo = repo;

    public Task<List<HealthLog>> GetAllAsync() => _repo.GetAllAsync();
    public Task<List<HealthLog>> GetByUserIdAsync(Guid userId) => _repo.GetByUserIdAsync(userId);
    public Task<HealthLog?> GetByIdAsync(Guid id) => _repo.GetByIdAsync(id);
    public Task<HealthLog> CreateAsync(HealthLog log) => _repo.CreateAsync(log);

    public async Task<bool> UpdateAsync(Guid id, Action<HealthLog> updater)
    {
        var log = await _repo.GetByIdAsync(id);
        if (log == null) return false;
        updater(log);
        await _repo.SaveChangesAsync();
        return true;
    }

    public Task<bool> DeleteAsync(Guid id) => _repo.DeleteAsync(id);
}
