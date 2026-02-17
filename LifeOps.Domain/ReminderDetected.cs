using LifeOps.Domain;

public record ReminderDetected : DomainEvent
{
    public string Title { get; init; }
    public DateTime DueDate { get; init; }
}