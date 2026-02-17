using LifeOps.Domain;

public class MemoryEventStore
{
    private readonly List<DomainEvent> _events = new();

    public void Append(DomainEvent domainEvent)
    {
        _events.Add(domainEvent);
    }

    public IReadOnlyList<DomainEvent> GetAll()
        => _events.AsReadOnly();
}
