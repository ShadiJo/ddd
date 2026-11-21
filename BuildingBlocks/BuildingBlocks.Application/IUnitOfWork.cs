namespace BuildingBlocks.Application
{
    public interface IUnitOfWork
    {
        Task Commit(CancellationToken ct);
    }
}
