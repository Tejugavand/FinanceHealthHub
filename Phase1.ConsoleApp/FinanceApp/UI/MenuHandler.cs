using FinanceApp.Models;
using FinanceApp.Services;

namespace FinanceApp.UI;

public class MenuHandler
{
    private readonly AccountService _accountService;
    private readonly TransactionService _transactionService;

    public MenuHandler(AccountService accountService, TransactionService transactionService)
    {
        _accountService = accountService;
        _transactionService = transactionService;
    }

    public void Run()
    {
        SeedDemoData();

        while (true)
        {
            ShowMainMenu();
            string choice = ConsoleHelper.ReadInput("Enter choice");

            switch (choice)
            {
                case "1": CreateAccount(); break;
                case "2": ViewAllAccounts(); break;
                case "3": DepositMoney(); break;
                case "4": WithdrawMoney(); break;
                case "5": TransferMoney(); break;
                case "6": ViewTransactionHistory(); break;
                case "7": DeleteAccount(); break;
                case "0": ExitApp(); return;
                default:
                    ConsoleHelper.PrintError("Invalid option. Try again.");
                    ConsoleHelper.Pause();
                    break;
            }
        }
    }

    private void ShowMainMenu()
    {
        Console.Clear();
        ConsoleHelper.PrintHeader("  Finance & Health Hub — Phase 1  ");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("  [1]  Create new account");
        Console.WriteLine("  [2]  View all accounts");
        Console.WriteLine("  [3]  Deposit money");
        Console.WriteLine("  [4]  Withdraw money");
        Console.WriteLine("  [5]  Transfer between accounts");
        Console.WriteLine("  [6]  Transaction history");
        Console.WriteLine("  [7]  Delete account");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  [0]  Exit");
        Console.ResetColor();
        Console.WriteLine();
    }

    private void CreateAccount()
    {
        ConsoleHelper.PrintHeader("  Create Account  ");
        string name = ConsoleHelper.ReadInput("Enter account holder name");

        if (string.IsNullOrWhiteSpace(name))
        {
            ConsoleHelper.PrintError("Name cannot be empty.");
            ConsoleHelper.Pause();
            return;
        }

        Account account = _accountService.CreateAccount(name);
        ConsoleHelper.PrintSuccess($"Account created for {account.OwnerName}");
        ConsoleHelper.PrintInfo($"Account Number: {account.AccountNumber}");
        ConsoleHelper.PrintInfo($"Opening Balance: ₹0.00");
        ConsoleHelper.Pause();
    }

    private void ViewAllAccounts()
    {
        ConsoleHelper.PrintHeader("  All Accounts  ");
        var accounts = _accountService.GetAllAccounts();

        if (accounts.Count == 0)
        {
            ConsoleHelper.PrintInfo("No accounts found.");
            ConsoleHelper.Pause();
            return;
        }

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"\n  {"Account No",-12} {"Owner",-20} {"Balance",14}  {"Created",-14}");
        ConsoleHelper.PrintSeparator();
        Console.ResetColor();

        foreach (var acc in accounts)
        {
            Console.ForegroundColor = acc.Balance >= 0 ? ConsoleColor.White : ConsoleColor.Red;
            Console.WriteLine($"  {acc.AccountNumber,-12} {acc.OwnerName,-20} ₹{acc.Balance,12:N2}  {acc.CreatedAt:dd MMM yyyy}");
        }

        Console.ResetColor();
        ConsoleHelper.Pause();
    }

    private void DepositMoney()
    {
        ConsoleHelper.PrintHeader("  Deposit  ");
        string accNum = ConsoleHelper.ReadInput("Account number");
        decimal amount = ConsoleHelper.ReadDecimal("Amount (₹)");
        string desc = ConsoleHelper.ReadInput("Description (optional)");

        var (success, message) = _transactionService.Deposit(accNum, amount, desc);

        if (success) ConsoleHelper.PrintSuccess(message);
        else ConsoleHelper.PrintError(message);

        ConsoleHelper.Pause();
    }

    private void WithdrawMoney()
    {
        ConsoleHelper.PrintHeader("  Withdraw  ");
        string accNum = ConsoleHelper.ReadInput("Account number");
        decimal amount = ConsoleHelper.ReadDecimal("Amount (₹)");
        string desc = ConsoleHelper.ReadInput("Description (optional)");

        var (success, message) = _transactionService.Withdraw(accNum, amount, desc);

        if (success) ConsoleHelper.PrintSuccess(message);
        else ConsoleHelper.PrintError(message);

        ConsoleHelper.Pause();
    }

    private void TransferMoney()
    {
        ConsoleHelper.PrintHeader("  Transfer  ");
        string from = ConsoleHelper.ReadInput("From account number");
        string to = ConsoleHelper.ReadInput("To account number");
        decimal amount = ConsoleHelper.ReadDecimal("Amount (₹)");

        var (success, message) = _transactionService.Transfer(from, to, amount);

        if (success) ConsoleHelper.PrintSuccess(message);
        else ConsoleHelper.PrintError(message);

        ConsoleHelper.Pause();
    }

    private void ViewTransactionHistory()
    {
        ConsoleHelper.PrintHeader("  Transaction History  ");
        string accNum = ConsoleHelper.ReadInput("Account number");

        var account = _accountService.GetByAccountNumber(accNum);
        if (account == null)
        {
            ConsoleHelper.PrintError("Account not found.");
            ConsoleHelper.Pause();
            return;
        }

        ConsoleHelper.PrintInfo($"Account: {account.AccountNumber}  |  Owner: {account.OwnerName}  |  Balance: ₹{account.Balance:N2}");
        ConsoleHelper.PrintSeparator();

        var history = _transactionService.GetHistory(accNum);

        if (history.Count == 0)
        {
            ConsoleHelper.PrintInfo("No transactions yet.");
            ConsoleHelper.Pause();
            return;
        }

        foreach (var tx in history)
        {
            Console.ForegroundColor = tx.Type == TransactionType.Deposit
                ? ConsoleColor.Green
                : ConsoleColor.Red;
            Console.WriteLine("  " + tx.ToString());
        }

        Console.ResetColor();
        ConsoleHelper.Pause();
    }

    private void DeleteAccount()
    {
        ConsoleHelper.PrintHeader("  Delete Account  ");
        string accNum = ConsoleHelper.ReadInput("Account number to delete");

        var account = _accountService.GetByAccountNumber(accNum);
        if (account == null)
        {
            ConsoleHelper.PrintError("Account not found.");
            ConsoleHelper.Pause();
            return;
        }

        ConsoleHelper.PrintInfo($"You are about to delete account {account.AccountNumber} owned by {account.OwnerName}.");
        string confirm = ConsoleHelper.ReadInput("Type YES to confirm");

        if (confirm == "YES")
        {
            _accountService.DeleteAccount(accNum);
            ConsoleHelper.PrintSuccess("Account deleted.");
        }
        else
        {
            ConsoleHelper.PrintInfo("Cancelled.");
        }

        ConsoleHelper.Pause();
    }

    private void ExitApp()
    {
        Console.Clear();
        ConsoleHelper.PrintHeader("  Goodbye!  ");
        ConsoleHelper.PrintInfo("Finance & Health Hub — see you next time.");
        Console.WriteLine();
    }

    private void SeedDemoData()
    {
        var rahul = _accountService.CreateAccount("Rahul Sharma");
        var priya = _accountService.CreateAccount("Priya Patel");

        _transactionService.Deposit(rahul.AccountNumber, 50000, "Opening balance");
        _transactionService.Deposit(rahul.AccountNumber, 15000, "Salary");
        _transactionService.Withdraw(rahul.AccountNumber, 3200, "Rent");

        _transactionService.Deposit(priya.AccountNumber, 30000, "Opening balance");
        _transactionService.Transfer(rahul.AccountNumber, priya.AccountNumber, 5000);
    }
}