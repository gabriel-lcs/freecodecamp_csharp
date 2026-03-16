namespace FinanceControl.Domain.Entities;

public class Category
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public string Color { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public ICollection<Transaction> Transactions { get; private set; }

    protected Category() { }

    public Category(string name, string description, string color)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        Color = color;
        CreatedAt = DateTime.UtcNow;
        Transactions = new List<Transaction>();
        
        Validate();
    }

    public void Update(string name, string description, string color)
    {
        Name = name;
        Description = description;
        Color = color;
        
        Validate();
    }

    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Category name is required");
    }
}