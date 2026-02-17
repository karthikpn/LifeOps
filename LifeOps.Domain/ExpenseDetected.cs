using LifeOps.Domain;

public record ExpenseDetected : DomainEvent
{
    public decimal Amount { get; init; }
    public string Merchant { get; init; }
    public DateTime Date { get; init; }
}
