namespace FinanceApp.Models;

public class Account
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string OwnerName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public decimal Balance { get; private set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public List<Transaction> Transactions { get; set; } = new();

    public void ApplyTransaction(Transaction transaction)
    {
        if (transaction.Type == TransactionType.Deposit)
            Balance += transaction.Amount;
        else
            Balance -= transaction.Amount;

        Transactions.Add(transaction);
    }
}