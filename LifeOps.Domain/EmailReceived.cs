using LifeOps.Domain;

public record EmailReceived : DomainEvent
{
    public string MessageId { get; init; }
    public string From { get; init; }
    public string Subject { get; init; }
    public string Body { get; init; }
}