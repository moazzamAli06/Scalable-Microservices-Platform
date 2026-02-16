using EventBus.Events;

namespace UserManagement.Infrastructure.IntegrationEvents.Events
{
    public record CompanyJoinRequestRejectedIntegrationEvent : IntegrationEvent
    {
        public string CompanyId { get; }
        public string CompanyName { get; }
        public string RequestUserId { get; }
        public string RejectedByUserId { get; }
        public string RejectedByUserName { get; }

        public CompanyJoinRequestRejectedIntegrationEvent(
            string companyId,
            string companyName,
            string requestUserId,
            string rejectedByUserId,
            string rejectedByUserName)
        {
            CompanyId = companyId;
            CompanyName = companyName;
            RequestUserId = requestUserId;
            RejectedByUserId = rejectedByUserId;
            RejectedByUserName = rejectedByUserName;
        }
    }
}
