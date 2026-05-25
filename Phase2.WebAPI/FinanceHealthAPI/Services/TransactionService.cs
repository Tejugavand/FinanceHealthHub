using FinanceHealthAPI.Models.Finance;
using FinanceHealthAPI.Repositories;

namespace FinanceHealthAPI.Services;

public class TransactionService
{
    private readonly IAccountRepository _accountRepo;
    private readonly ITransactionRepository _transactionRepo;

    public TransactionService(IAccountRepository accountRepo, ITransactionRepository transactionRepo)
    {
        _accountRepo = accountRepo;
        _transactionRepo = transactionRepo;
    }

    public Task<List<Transaction>> GetHistoryAsync(Guid accountId) => _transactionRepo.GetByAccountIdAsync(accountId);

    public async Task<(bool Success, string Message, Transaction? Data)> DepositAsync(Guid accountId, decimal amount, string description)
    {
        var account = await _accountRepo.GetByIdAsync(accountId);
        if (account == null) return (false, "Account not found.", null);
        if (amount <= 0) return (false, "Amount must be greater than 0.", null);

        account.Balance += amount;
        await _accountRepo.SaveChangesAsync();

        var tx = await _transactionRepo.CreateAsync(new Transaction
        {
            AccountId = accountId, Type = TransactionType.Deposit, Amount = amount, Description = description
        });
        return (true, "Deposit successful.", tx);
    }

    public async Task<(bool Success, string Message, Transaction? Data)> WithdrawAsync(Guid accountId, decimal amount, string description)
    {
        var account = await _accountRepo.GetByIdAsync(accountId);
        if (account == null) return (false, "Account not found.", null);
        if (amount <= 0) return (false, "Amount must be greater than 0.", null);
        if (account.Balance < amount) return (false, "Insufficient funds.", null);

        account.Balance -= amount;
        await _accountRepo.SaveChangesAsync();

        var tx = await _transactionRepo.CreateAsync(new Transaction
        {
            AccountId = accountId, Type = TransactionType.Withdrawal, Amount = amount, Description = description
        });
        return (true, "Withdrawal successful.", tx);
    }

    public async Task<(bool Success, string Message)> TransferAsync(Guid fromId, Guid toId, decimal amount)
    {
        var (ok, msg, _) = await WithdrawAsync(fromId, amount, $"Transfer to {toId}");
        if (!ok) return (false, msg);

        var (ok2, msg2, _) = await DepositAsync(toId, amount, $"Transfer from {fromId}");
        if (!ok2)
        {
            await DepositAsync(fromId, amount, "Transfer reversal");
            return (false, msg2);
        }
        return (true, "Transfer successful.");
    }
}
