using FinanceApp.Models;

namespace FinanceApp.Services;

public class AccountService
{
    private readonly List<Account> _accounts = new();

    public Account CreateAccount(string ownerName)
    {
        var account = new Account
        {
            OwnerName = ownerName,
            AccountNumber = GenerateAccountNumber()
        };
        _accounts.Add(account);
        return account;
    }

    public List<Account> GetAllAccounts() => _accounts;

    public Account? GetByAccountNumber(string accountNumber) =>
        _accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);

    public bool AccountExists(string accountNumber) =>
        _accounts.Any(a => a.AccountNumber == accountNumber);

    public void DeleteAccount(string accountNumber)
    {
        var account = GetByAccountNumber(accountNumber);
        if (account != null)
            _accounts.Remove(account);
    }

    private string GenerateAccountNumber()
    {
        string number;
        do
        {
            number = "ACC" + Random.Shared.Next(10000, 99999).ToString();
        } while (AccountExists(number));

        return number;
    }
}