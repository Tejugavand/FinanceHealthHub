using System.Text;
using System.Text.Json;
using FinanceHealthAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceHealthAPI.Services;

public class AiAdvisorService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly HttpClient _http;

    private const string GeminiUrl =
        "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key=";

    public AiAdvisorService(AppDbContext db, IConfiguration config, IHttpClientFactory httpFactory)
    {
        _db = db;
        _config = config;
        _http = httpFactory.CreateClient();
    }

    public async Task<string> GetFinanceAdviceAsync(Guid userId)
    {
        var user = await _db.Users
            .Include(u => u.Accounts).ThenInclude(a => a.Transactions)
            .Include(u => u.Budgets)
            .Include(u => u.Goals)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null) return "User not found.";

        var totalBalance = user.Accounts.Sum(a => a.Balance);
        var totalDeposits = user.Accounts.SelectMany(a => a.Transactions)
            .Where(t => t.Type == Models.Finance.TransactionType.Deposit).Sum(t => t.Amount);
        var totalWithdrawals = user.Accounts.SelectMany(a => a.Transactions)
            .Where(t => t.Type == Models.Finance.TransactionType.Withdrawal).Sum(t => t.Amount);
        var budgetSummary = string.Join(", ", user.Budgets.Select(b =>
            $"{b.Category}: spent ₹{b.SpentAmount} of ₹{b.LimitAmount} limit"));
        var goalSummary = string.Join(", ", user.Goals.Select(g =>
            $"{g.Title}: {g.ProgressPercent:F0}% complete"));

        var prompt = $"""
            You are a personal finance advisor. Analyze this user's financial data and give 3-5 concise, actionable recommendations.

            User: {user.FullName}
            Total Balance: ₹{totalBalance}
            Total Deposits: ₹{totalDeposits}
            Total Withdrawals: ₹{totalWithdrawals}
            Budget Status: {(string.IsNullOrEmpty(budgetSummary) ? "No budgets set" : budgetSummary)}
            Goals: {(string.IsNullOrEmpty(goalSummary) ? "No goals set" : goalSummary)}

            Provide practical, personalized financial advice based on this data.
            """;

        return await CallGeminiAsync(prompt);
    }

    public async Task<string> GetHealthAdviceAsync(Guid userId)
    {
        var logs = await _db.HealthLogs
            .Where(h => h.UserId == userId)
            .OrderByDescending(h => h.Date)
            .Take(7)
            .ToListAsync();

        if (!logs.Any())
            return "No health logs found. Start logging your daily health data to get personalized advice.";

        var avgCaloriesBurned = logs.Average(l => l.CaloriesBurned);
        var avgCaloriesConsumed = logs.Average(l => l.CaloriesConsumed);
        var avgSleep = logs.Average(l => l.SleepHours);
        var avgWater = logs.Average(l => l.WaterIntakeLiters);
        var avgExercise = logs.Average(l => l.ExerciseDurationMinutes);
        var exercises = string.Join(", ", logs.Select(l => l.ExerciseType).Distinct());

        var prompt = $"""
            You are a personal health and wellness advisor. Analyze this user's health data from the last 7 days and give 3-5 concise, actionable recommendations.

            Average Daily Stats:
            - Calories Burned: {avgCaloriesBurned:F0}
            - Calories Consumed: {avgCaloriesConsumed:F0}
            - Sleep Hours: {avgSleep:F1}
            - Water Intake: {avgWater:F1} liters
            - Exercise Duration: {avgExercise:F0} minutes
            - Exercise Types: {exercises}

            Provide practical, personalized health and wellness advice based on this data.
            """;

        return await CallGeminiAsync(prompt);
    }

    public async Task<string> GetGoalAdviceAsync(Guid userId)
    {
        var goals = await _db.Goals.Where(g => g.UserId == userId).ToListAsync();
        if (!goals.Any())
            return "No goals found. Create finance or health goals to get personalized guidance.";

        var goalDetails = string.Join("\n", goals.Select(g =>
            $"- {g.Title} ({g.Type}): {g.ProgressPercent:F0}% complete, deadline {g.Deadline:dd MMM yyyy}"));

        var prompt = $"""
            You are a personal goal coach. Analyze these goals and give specific, motivating advice for each one.

            Goals:
            {goalDetails}

            Provide actionable steps and motivation to help achieve these goals.
            """;

        return await CallGeminiAsync(prompt);
    }

    public async Task<string> AskAsync(Guid userId, string question)
    {
        var user = await _db.Users.FindAsync(userId);
        var prompt = $"""
            You are an AI assistant for a personal finance and health app.
            User: {user?.FullName ?? "User"}
            Question: {question}

            Answer concisely and helpfully.
            """;

        return await CallGeminiAsync(prompt);
    }

    private async Task<string> CallGeminiAsync(string prompt)
    {
        try
        {
            var apiKey = _config["Claude:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
                return "AI advisor is not configured. Please add your Gemini API key in appsettings.json.";

            var url = GeminiUrl + apiKey;
            var body = JsonSerializer.Serialize(new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                }
            });

            var response = await _http.PostAsync(url,
                new StringContent(body, Encoding.UTF8, "application/json"));

            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return $"Gemini API error: {json}";

            using var doc = JsonDocument.Parse(json);
            return doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? "No response from AI.";
        }
        catch (Exception ex)
        {
            return $"AI service error: {ex.Message}";
        }
    }
}
