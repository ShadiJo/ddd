namespace Loan.Domain;

public abstract class AggregateRoot<TId>
{
    private readonly List<IDomainEvent> _domainEvents = new();
 
    public TId Id { get; protected set; } = default!;
 
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents;
 
    public void ClearDomainEvents() => _domainEvents.Clear();
 
    protected void Raise(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
}
