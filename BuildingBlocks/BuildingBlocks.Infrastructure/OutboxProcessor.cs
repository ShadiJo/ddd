using BuildingBlocks.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace BuildingBlocks.Infrastructure
{
    public sealed class OutboxProcessor<TDbContext> : BackgroundService where TDbContext : DbContext
    {
        private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(5);
        private const int BatchSize = 50;
        private const int MaxAttempts = 10; // after this the message is left for manual review

        private readonly IServiceScopeFactory _scopes;
        private readonly ILogger<OutboxProcessor<TDbContext>> _logger;

        public OutboxProcessor(IServiceScopeFactory scopes, ILogger<OutboxProcessor<TDbContext>> logger)
        {
            _scopes = scopes;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(PollInterval);

            do
            {
                try
                {
                    await ProcessBatch(stoppingToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogError(ex, "Outbox batch failed; it will be retried.");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }

        private async Task ProcessBatch(CancellationToken ct)
        {
            using var scope = _scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<TDbContext>();
            var publisher = scope.ServiceProvider.GetRequiredService<IIntegrationEventPublisher>();
            var clock = scope.ServiceProvider.GetRequiredService<TimeProvider>();

            var batch = await db.Set<OutboxMessage>()
                .Where(m => m.ProcessedAt == null && m.Attempts < MaxAttempts)
                .OrderBy(m => m.CreatedAt)
                .Take(BatchSize)
                .ToListAsync(ct);

            foreach (var message in batch)
            {
                try
                {
                    var type = Type.GetType(message.Type, throwOnError: true)!;
                    var payload = JsonSerializer.Deserialize(message.Payload, type)!;

                    await publisher.Publish(payload, ct);
                    message.MarkProcessed(clock.GetUtcNow());
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    message.MarkFailed(ex.Message);
                    _logger.LogWarning(ex, "Outbox message {MessageId} failed (attempt {Attempts}).",
                        message.Id, message.Attempts);

                    await db.SaveChangesAsync(ct);
                    break; // keep the order: later messages wait until this one succeeds or is parked
                }

                // Save after each message, so a crash repeats at most one delivery.
                await db.SaveChangesAsync(ct);
            }
        }
    }
}
