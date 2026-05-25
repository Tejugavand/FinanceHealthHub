using FinanceHealthAPI.Models.Finance;
using FinanceHealthAPI.Models.Goals;
using FinanceHealthAPI.Models.Health;
using FinanceHealthAPI.Models.Users;

namespace FinanceHealthAPI.Data;

public static class SeedData
{
    private static DateTime Utc(int year, int month, int day) =>
        DateTime.SpecifyKind(new DateTime(year, month, day), DateTimeKind.Utc);

    public static async Task SeedAsync(AppDbContext db)
    {
        if (db.Users.Any()) return;

        // FIX: Seed users WITH a hashed password so they can actually log in.
        // Default password for both seeded accounts is: Password123!
        var user1 = new User
        {
            FullName = "Pratik Shah",
            Email = "pratik@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            Role = "User",
            CreatedAt = DateTime.UtcNow
        };
        var user2 = new User
        {
            FullName = "Priya Patel",
            Email = "priya@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            Role = "User",
            CreatedAt = DateTime.UtcNow
        };
        await db.Users.AddRangeAsync(user1, user2);
        await db.SaveChangesAsync();

        var acc1 = new Account { UserId = user1.Id, OwnerName = user1.FullName, AccountNumber = "ACC10001", Balance = 61800, CreatedAt = DateTime.UtcNow };
        var acc2 = new Account { UserId = user2.Id, OwnerName = user2.FullName, AccountNumber = "ACC10002", Balance = 35000, CreatedAt = DateTime.UtcNow };
        await db.Accounts.AddRangeAsync(acc1, acc2);
        await db.SaveChangesAsync();

        await db.Transactions.AddRangeAsync(
            new Transaction { AccountId = acc1.Id, Type = TransactionType.Deposit, Amount = 50000, Description = "Opening balance", CreatedAt = DateTime.UtcNow },
            new Transaction { AccountId = acc1.Id, Type = TransactionType.Deposit, Amount = 15000, Description = "Salary", CreatedAt = DateTime.UtcNow },
            new Transaction { AccountId = acc1.Id, Type = TransactionType.Withdrawal, Amount = 3200, Description = "Rent", CreatedAt = DateTime.UtcNow },
            new Transaction { AccountId = acc2.Id, Type = TransactionType.Deposit, Amount = 30000, Description = "Opening balance", CreatedAt = DateTime.UtcNow },
            new Transaction { AccountId = acc2.Id, Type = TransactionType.Deposit, Amount = 5000, Description = "Transfer from ACC10001", CreatedAt = DateTime.UtcNow }
        );

        await db.Budgets.AddRangeAsync(
            new Budget { UserId = user1.Id, Category = "Food", LimitAmount = 8000, SpentAmount = 3200, Month = Utc(2026, 5, 1), CreatedAt = DateTime.UtcNow },
            new Budget { UserId = user1.Id, Category = "Transport", LimitAmount = 3000, SpentAmount = 1500, Month = Utc(2026, 5, 1), CreatedAt = DateTime.UtcNow }
        );

        await db.Goals.AddRangeAsync(
            new Goal { UserId = user1.Id, Title = "Emergency Fund", Type = GoalType.Finance, TargetValue = 100000, CurrentValue = 61800, Deadline = Utc(2026, 12, 31), CreatedAt = DateTime.UtcNow },
            new Goal { UserId = user1.Id, Title = "Run 5K", Type = GoalType.Health, TargetValue = 5, CurrentValue = 2, Deadline = Utc(2026, 8, 1), CreatedAt = DateTime.UtcNow }
        );

        await db.HealthLogs.AddRangeAsync(
            new HealthLog { UserId = user1.Id, Date = DateTime.UtcNow.AddDays(-1), CaloriesBurned = 450, CaloriesConsumed = 1800, WaterIntakeLiters = 2.5, SleepHours = 7, ExerciseType = "Running", ExerciseDurationMinutes = 30 },
            new HealthLog { UserId = user1.Id, Date = DateTime.UtcNow, CaloriesBurned = 300, CaloriesConsumed = 2000, WaterIntakeLiters = 3, SleepHours = 8, ExerciseType = "Cycling", ExerciseDurationMinutes = 45 }
        );

        await db.SaveChangesAsync();
    }
}