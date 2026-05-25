namespace FinanceApp.Models;

public class Transaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public override string ToString()
    {
        string sign = Type == TransactionType.Deposit ? "+" : "-";
        string color = Type == TransactionType.Deposit ? "credit" : "debit";
        return $"[{CreatedAt:dd MMM yyyy HH:mm}]  {sign}₹{Amount,10:N2}  {Description}";
    }
}