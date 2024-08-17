using EventBus.Events;

namespace Identity.Infrastructure.IntegrationEvents
{
    public interface IIdentityIntegrationEventService
    {
        Task SaveEventAndIdentityContextChangesAsync(IntegrationEvent evt);
        Task PublishThroughEventBusAsync(IntegrationEvent evt);
    }
}
