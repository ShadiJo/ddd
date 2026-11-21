using BuildingBlocks.Application;
using BuildingBlocks.Domain;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Concurrent;

namespace BuildingBlocks.Infrastructure
{
    public sealed class DomainEventDispatcher : IDomainEventDispatcher
    {
        private static readonly ConcurrentDictionary<Type, HandlerInvoker> Invokers = new();

        private readonly IServiceProvider _services;

        public DomainEventDispatcher(IServiceProvider services) => _services = services;

        public async Task Dispatch(IEnumerable<IDomainEvent> events, CancellationToken ct)
        {
            // Events are handled one at a time, in the order they were raised.
            foreach (var domainEvent in events)
            {
                var invoker = Invokers.GetOrAdd(domainEvent.GetType(), CreateInvoker);
                await invoker.Invoke(domainEvent, _services, ct);
            }
        }

        private static HandlerInvoker CreateInvoker(Type eventType) =>
            (HandlerInvoker)Activator.CreateInstance(
                typeof(HandlerInvoker<>).MakeGenericType(eventType))!;

        // The wrapper avoids reflection on every call: the generic type is built once
        // per event type, and the call itself is strongly typed.
        private abstract class HandlerInvoker
        {
            public abstract Task Invoke(IDomainEvent domainEvent, IServiceProvider services, CancellationToken ct);
        }

        private sealed class HandlerInvoker<TEvent> : HandlerInvoker where TEvent : IDomainEvent
        {
            public override async Task Invoke(
                IDomainEvent domainEvent, IServiceProvider services, CancellationToken ct)
            {
                // Zero handlers is valid: an event may have no listeners yet.
                foreach (var handler in services.GetServices<IDomainEventHandler<TEvent>>())
                    await handler.Handle((TEvent)domainEvent, ct);
            }
        }
    }
}
