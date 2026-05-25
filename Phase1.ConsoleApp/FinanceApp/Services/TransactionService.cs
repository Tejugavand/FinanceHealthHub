using FinanceApp.Models;

namespace FinanceApp.Services;

public class TransactionService
{
    private readonly AccountService _accountService;

    public TransactionService(AccountService accountService)
    {
        _accountService = accountService;
    }

    public (bool Success, string Message) Deposit(string accountNumber, decimal amount, string description)
    {
        if (amount <= 0)
            return (false, "Deposit amount must be greater than zero.");

        var account = _accountService.GetByAccountNumber(accountNumber);
        if (account == null)
            return (false, "Account not found.");

        var transaction = new Transaction
        {
            Type = TransactionType.Deposit,
            Amount = amount,
            Description = string.IsNullOrWhiteSpace(description) ? "Deposit" : description
        };

        account.ApplyTransaction(transaction);
        return (true, $"₹{amount:N2} deposited successfully. New balance: ₹{account.Balance:N2}");
    }

    public (bool Success, string Message) Withdraw(string accountNumber, decimal amount, string description)
    {
        if (amount <= 0)
            return (false, "Withdrawal amount must be greater than zero.");

        var account = _accountService.GetByAccountNumber(accountNumber);
        if (account == null)
            return (false, "Account not found.");

        if (account.Balance < amount)
            return (false, $"Insufficient funds. Available balance: ₹{account.Balance:N2}");

        var transaction = new Transaction
        {
            Type = TransactionType.Withdrawal,
            Amount = amount,
            Description = string.IsNullOrWhiteSpace(description) ? "Withdrawal" : description
        };

        account.ApplyTransaction(transaction);
        return (true, $"₹{amount:N2} withdrawn successfully. New balance: ₹{account.Balance:N2}");
    }

    public (bool Success, string Message) Transfer(string fromAccount, string toAccount, decimal amount)
    {
        if (fromAccount == toAccount)
            return (false, "Cannot transfer to the same account.");

        var (withdrawOk, withdrawMsg) = Withdraw(fromAccount, amount, $"Transfer to {toAccount}");
        if (!withdrawOk)
            return (false, withdrawMsg);

        var (depositOk, depositMsg) = Deposit(toAccount, amount, $"Transfer from {fromAccount}");
        if (!depositOk)
        {
            Deposit(fromAccount, amount, "Transfer reversal");
            return (false, "Transfer failed. Amount has been reversed.");
        }

        return (true, $"₹{amount:N2} transferred successfully.");
    }

    public List<Transaction> GetHistory(string accountNumber)
    {
        var account = _accountService.GetByAccountNumber(accountNumber);
        return account?.Transactions ?? new List<Transaction>();
    }
}