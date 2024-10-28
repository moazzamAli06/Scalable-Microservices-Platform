using EventBus.Events;

namespace UserManagement.Infrastructure.IntegrationEvents.Events
{
    public record AddOrUpdateInterestIntegrationEvent : IntegrationEvent
    {
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public bool IsDelete { get; set; }

        public AddOrUpdateInterestIntegrationEvent(string title, bool isActive, bool isDelete)
        {
            Title = title;
            IsActive = isActive;
            IsDelete = isDelete;
        }
    }
}
