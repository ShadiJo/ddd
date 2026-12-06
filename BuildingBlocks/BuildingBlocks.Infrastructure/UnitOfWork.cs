using BuildingBlocks.Application;
using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Infrastructure
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private const int MaxRounds = 10; // handlers may raise more events; guard against loops
        private const string VersionProperty = nameof(AggregateRoot<int>.Version);

        private readonly DbContext _db;
        private readonly IDomainEventDispatcher _dispatcher;

        public UnitOfWork(DbContext db, IDomainEventDispatcher dispatcher)
        {
            _db = db;
            _dispatcher = dispatcher;
        }

        public async Task Commit(CancellationToken ct)
        {
            // Every state change of an aggregate raises a domain event, so an aggregate that
            // raised events during this commit has changed, even when only its owned
            // children (installments, guarantors) changed and the root row looks untouched.
            var changedAggregates = new HashSet<object>(ReferenceEqualityComparer.Instance);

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
                {
                    changedAggregates.Add(aggregate);
                    aggregate.ClearDomainEvents();
                }

                await _dispatcher.Dispatch(events, ct);
            }

            IncrementVersions(changedAggregates);

            try
            {
                // One SaveChanges = one transaction: aggregate changes + whatever handlers added.
                await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Another transaction changed the same aggregate after we loaded it.
                throw new ConcurrencyException(
                    "The data was changed by another operation. Reload it and try again.",
                    ex
                );
            }
        }

        // The version is the optimistic concurrency token: EF adds "WHERE Version = <loaded value>"
        // to the UPDATE, so two commands that loaded the same version cannot both succeed.
        // For that to work the version must actually change, and only this class knows when
        // the aggregate has changed, so it moves the version forward here, once per commit.
        private void IncrementVersions(HashSet<object> changedAggregates)
        {
            // Entries() detects changes first, so entry.State already reflects scalar changes.
            foreach (var entry in _db.ChangeTracker.Entries<IHasDomainEvents>().ToList())
            {
                // A new aggregate starts at version 0, and a deleted one has nothing to protect.
                if (entry.State is EntityState.Added or EntityState.Deleted or EntityState.Detached)
                    continue;

                if (entry.Metadata.FindProperty(VersionProperty) is null)
                    continue;

                var changed =
                    entry.State == EntityState.Modified || changedAggregates.Contains(entry.Entity);
                if (!changed)
                    continue;

                // Setting the value also marks the root row as modified, so the UPDATE (and its
                // version check) runs even when only owned children were changed.
                var version = entry.Property(VersionProperty);
                version.CurrentValue = (int)version.OriginalValue! + 1;
            }
        }
    }
}
