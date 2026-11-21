namespace BuildingBlocks.Application
{
    // Delivers one message to the outside world (in-process handlers, or a broker).
    public interface IIntegrationEventPublisher
    {
        Task Publish(object message, CancellationToken ct);
    }
}
