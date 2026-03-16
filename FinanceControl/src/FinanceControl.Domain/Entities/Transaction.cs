namespace FinanceControl.Domain.Entities;

public class Transaction
{
    public Guid Id { get; private set; }
    public string Description { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime Date { get; private set; }
    public TransactionType Type { get; private set; }
    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    protected Transaction() { }

    public Transaction(string description, decimal amount, DateTime date, 
                      TransactionType type, Guid categoryId)
    {
        Id = Guid.NewGuid();
        Description = description;
        Amount = amount;
        Date = date;
        Type = type;
        CategoryId = categoryId;
        CreatedAt = DateTime.UtcNow;
        
        Validate();
    }

    public void Update(string description, decimal amount, DateTime date, Guid categoryId)
    {
        Description = description;
        Amount = amount;
        Date = date;
        CategoryId = categoryId;
        UpdatedAt = DateTime.UtcNow;
        
        Validate();
    }

    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(Description))
            throw new ArgumentException("Description is required");
        
        if (Amount <= 0)
            throw new ArgumentException("Amount must be greater than zero");
        
        if (Date > DateTime.UtcNow)
            throw new ArgumentException("Date cannot be in the future");
    }
}

public enum TransactionType
{
    Expense = 1,
    Income = 2
}