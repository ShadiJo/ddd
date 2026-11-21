namespace BuildingBlocks.Application
{
    public interface IOutbox
    {
        Task Add<TMessage>(TMessage message, CancellationToken ct = default) where TMessage : class;
    }
}
