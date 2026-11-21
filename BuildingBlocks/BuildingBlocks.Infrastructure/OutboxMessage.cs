using System.Text.Json;

namespace BuildingBlocks.Infrastructure
{
    public sealed class OutboxMessage
    {
        public Guid Id { get; private set; }
        public string Type { get; private set; } = default!;
        public string Payload { get; private set; } = default!;
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset? ProcessedAt { get; private set; }
        public int Attempts { get; private set; }
        public string? LastError { get; private set; }

        private OutboxMessage() { } // for EF Core

        public static OutboxMessage Create(object message, DateTimeOffset now) => new()
        {
            Id = Guid.NewGuid(),
            Type = message.GetType().AssemblyQualifiedName!,
            Payload = JsonSerializer.Serialize(message, message.GetType()),
            CreatedAt = now
        };

        public void MarkProcessed(DateTimeOffset now)
        {
            ProcessedAt = now;
            LastError = null;
        }

        public void MarkFailed(string error)
        {
            Attempts++;
            LastError = error.Length > 2000 ? error[..2000] : error;
        }
    }
}
