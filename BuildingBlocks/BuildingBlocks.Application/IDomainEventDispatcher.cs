using BuildingBlocks.Domain;

namespace BuildingBlocks.Application
{
    public interface IDomainEventDispatcher
    {
        Task Dispatch(IEnumerable<IDomainEvent> events, CancellationToken ct);
    }
}
