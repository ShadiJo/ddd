namespace BuildingBlocks.Domain
{
    public abstract class AggregateRoot<TId> : Entity<TId>, IHasDomainEvents
    where TId : notnull
    {
        private readonly List<IDomainEvent> _domainEvents = new();

        // Optimistic concurrency token. Configure it as a concurrency token in your ORM
        // so two simultaneous changes to the same aggregate cannot both succeed.
        public int Version { get; protected set; }

        public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        public void ClearDomainEvents() => _domainEvents.Clear();

        // Protected: only the aggregate itself may announce what happened to it.
        protected void Raise(IDomainEvent domainEvent)
        {
            ArgumentNullException.ThrowIfNull(domainEvent);
            _domainEvents.Add(domainEvent);
        }
    }

}
