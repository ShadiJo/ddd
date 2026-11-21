using BuildingBlocks.Application;
using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Infrastructure
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private const int MaxRounds = 10; // handlers may raise more events; guard against loops

        private readonly DbContext _db;
        private readonly IDomainEventDispatcher _dispatcher;

        public UnitOfWork(DbContext db, IDomainEventDispatcher dispatcher)
        {
            _db = db;
            _dispatcher = dispatcher;
        }

        public async Task Commit(CancellationToken ct)
        {
            for (var round = 0; round < MaxRounds; round++)
            {
                var aggregates = _db.ChangeTracker
                    .Entries<IHasDomainEvents>()
                    .Select(e => e.Entity)
                    .Where(a => a.DomainEvents.Count > 0)
                    .ToList();

                if (aggregates.Count == 0)
                    break;

                // Copy first, then clear, so the same event is never dispatched twice.
                var events = aggregates.SelectMany(a => a.DomainEvents).ToList();
                foreach (var aggregate in aggregates)
                    aggregate.ClearDomainEvents();

                await _dispatcher.Dispatch(events, ct);
            }

            // One SaveChanges = one transaction: aggregate changes + whatever handlers added.
            await _db.SaveChangesAsync(ct);
        }
    }
}
