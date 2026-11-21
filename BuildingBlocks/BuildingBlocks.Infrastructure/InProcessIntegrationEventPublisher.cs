using BuildingBlocks.Application;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Infrastructure
{
    public sealed class InProcessIntegrationEventPublisher : IIntegrationEventPublisher
    {
        private readonly IServiceScopeFactory _scopes;

        public InProcessIntegrationEventPublisher(IServiceScopeFactory scopes) => _scopes = scopes;

        public async Task Publish(object message, CancellationToken ct)
        {
            using var scope = _scopes.CreateScope();

            var handlerType = typeof(IIntegrationEventHandler<>).MakeGenericType(message.GetType());
            var handle = handlerType.GetMethod(nameof(IIntegrationEventHandler<object>.Handle))!;

            foreach (var handler in scope.ServiceProvider.GetServices(handlerType))
                await (Task)handle.Invoke(handler, new[] { message, ct })!;
        }
    }

}
