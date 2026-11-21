using BuildingBlocks.Application;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Infrastructure
{
    public sealed class EfOutbox : IOutbox
    {
        private readonly DbContext _db;
        private readonly TimeProvider _clock;

        public EfOutbox(DbContext db, TimeProvider clock)
        {
            _db = db;
            _clock = clock;
        }

        public Task Add<TMessage>(TMessage message, CancellationToken ct = default) where TMessage : class
        {
            ArgumentNullException.ThrowIfNull(message);

            _db.Set<OutboxMessage>().Add(OutboxMessage.Create(message, _clock.GetUtcNow()));
            return Task.CompletedTask;
        }
    }

}
