namespace BuildingBlocks.Application
{
    public interface IIntegrationEventHandler<in TMessage> where TMessage : class
    {
        Task Handle(TMessage message, CancellationToken ct);
    }
}
