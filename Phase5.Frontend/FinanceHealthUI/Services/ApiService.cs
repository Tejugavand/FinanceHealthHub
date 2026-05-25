using System.Net.Http.Json;
using System.Text.Json;
using FinanceHealthUI.Models;

namespace FinanceHealthUI.Services;

public class ApiService
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public ApiService(HttpClient http) => _http = http;

    // Auth
    public async Task<(bool Success, string Message, AuthResponse? Data)> RegisterAsync(string fullName, string email, string password)
    {
        var res = await _http.PostAsJsonAsync("api/auth/register", new { fullName, email, password });
        if (!res.IsSuccessStatusCode) return (false, await GetError(res), null);
        var json = await res.Content.ReadFromJsonAsync<JsonElement>();
        var data = json.GetProperty("data").Deserialize<AuthResponse>(JsonOpts);
        return (true, "Registered!", data);
    }

    public async Task<(bool Success, string Message, AuthResponse? Data)> LoginAsync(string email, string password)
    {
        var res = await _http.PostAsJsonAsync("api/auth/login", new { email, password });
        if (!res.IsSuccessStatusCode) return (false, await GetError(res), null);
        var json = await res.Content.ReadFromJsonAsync<JsonElement>();
        var data = json.GetProperty("data").Deserialize<AuthResponse>(JsonOpts);
        return (true, "Logged in!", data);
    }

    // Accounts
    public Task<List<AccountModel>?> GetAccountsAsync() =>
        _http.GetFromJsonAsync<List<AccountModel>>("api/accounts", JsonOpts);

    public async Task<AccountModel?> CreateAccountAsync(string ownerName, Guid userId)
    {
        var res = await _http.PostAsJsonAsync("api/accounts", new { userId, ownerName });
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<AccountModel>(JsonOpts) : null;
    }

    public async Task<bool> DeleteAccountAsync(Guid id)
    {
        var res = await _http.DeleteAsync($"api/accounts/{id}");
        return res.IsSuccessStatusCode;
    }

    // Transactions
    public Task<List<TransactionModel>?> GetTransactionHistoryAsync(Guid accountId) =>
        _http.GetFromJsonAsync<List<TransactionModel>>($"api/transactions/history/{accountId}", JsonOpts);

    public async Task<bool> DepositAsync(Guid accountId, decimal amount, string description)
    {
        var res = await _http.PostAsJsonAsync("api/transactions/deposit", new { accountId, amount, description });
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> WithdrawAsync(Guid accountId, decimal amount, string description)
    {
        var res = await _http.PostAsJsonAsync("api/transactions/withdraw", new { accountId, amount, description });
        return res.IsSuccessStatusCode;
    }

    // Budgets
    public Task<List<BudgetModel>?> GetBudgetsAsync() =>
        _http.GetFromJsonAsync<List<BudgetModel>>("api/budgets", JsonOpts);

    public async Task<bool> CreateBudgetAsync(Guid userId, string category, decimal limitAmount, DateTime month)
    {
        var res = await _http.PostAsJsonAsync("api/budgets", new { userId, category, limitAmount, month });
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteBudgetAsync(Guid id)
    {
        var res = await _http.DeleteAsync($"api/budgets/{id}");
        return res.IsSuccessStatusCode;
    }

    // Goals
    public Task<List<GoalModel>?> GetGoalsAsync() =>
        _http.GetFromJsonAsync<List<GoalModel>>("api/goals", JsonOpts);

    public async Task<bool> CreateGoalAsync(Guid userId, string title, string description, int type, decimal targetValue, DateTime deadline)
    {
        var res = await _http.PostAsJsonAsync("api/goals", new { userId, title, description, type, targetValue, deadline });
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateGoalProgressAsync(Guid id, decimal currentValue)
    {
        var res = await _http.PutAsJsonAsync($"api/goals/{id}", new { currentValue });
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteGoalAsync(Guid id)
    {
        var res = await _http.DeleteAsync($"api/goals/{id}");
        return res.IsSuccessStatusCode;
    }

    // Health Logs
    public Task<List<HealthLogModel>?> GetHealthLogsAsync() =>
        _http.GetFromJsonAsync<List<HealthLogModel>>("api/healthlogs", JsonOpts);

    public async Task<bool> CreateHealthLogAsync(Guid userId, DateTime date, int caloriesBurned, int caloriesConsumed,
        double waterIntakeLiters, double sleepHours, string exerciseType, int exerciseDurationMinutes, string notes)
    {
        var res = await _http.PostAsJsonAsync("api/healthlogs", new
        {
            userId, date, caloriesBurned, caloriesConsumed,
            waterIntakeLiters, sleepHours, exerciseType, exerciseDurationMinutes, notes
        });
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteHealthLogAsync(Guid id)
    {
        var res = await _http.DeleteAsync($"api/healthlogs/{id}");
        return res.IsSuccessStatusCode;
    }

    // AI Advisor
    public async Task<string> GetFinanceAdviceAsync()
    {
        var res = await _http.GetFromJsonAsync<JsonElement>("api/aiadvisor/finance");
        return res.GetProperty("advice").GetString() ?? "";
    }

    public async Task<string> GetHealthAdviceAsync()
    {
        var res = await _http.GetFromJsonAsync<JsonElement>("api/aiadvisor/health");
        return res.GetProperty("advice").GetString() ?? "";
    }

    public async Task<string> GetGoalAdviceAsync()
    {
        var res = await _http.GetFromJsonAsync<JsonElement>("api/aiadvisor/goals");
        return res.GetProperty("advice").GetString() ?? "";
    }

    public async Task<string> AskAiAsync(string question)
    {
        var res = await _http.PostAsJsonAsync("api/aiadvisor/ask", new { question });
        var json = await res.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("answer").GetString() ?? "";
    }

    private static async Task<string> GetError(HttpResponseMessage res)
    {
        try
        {
            var json = await res.Content.ReadFromJsonAsync<JsonElement>();
            return json.GetProperty("message").GetString() ?? res.ReasonPhrase ?? "Error";
        }
        catch { return res.ReasonPhrase ?? "Error"; }
    }
}
