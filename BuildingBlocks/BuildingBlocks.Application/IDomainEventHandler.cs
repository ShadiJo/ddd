using BuildingBlocks.Domain;

namespace BuildingBlocks.Application
{
    public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
    {
        Task Handle(TEvent domainEvent, CancellationToken ct);
    }
}
