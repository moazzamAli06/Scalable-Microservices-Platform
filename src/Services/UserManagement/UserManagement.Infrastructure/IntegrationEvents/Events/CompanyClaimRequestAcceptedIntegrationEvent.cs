using EventBus.Events;

namespace UserManagement.Infrastructure.IntegrationEvents.Events
{
    public record CompanyClaimRequestAcceptedIntegrationEvent : IntegrationEvent
    {
        public string CompanyId { get; }
        public string CompanyName { get; }
        public string RequestUserId { get; }
        public string RequestUserName { get; }
        public string ApprovedByUserId { get; }
        public string ApprovedByUserName { get; }

        public CompanyClaimRequestAcceptedIntegrationEvent(
            string companyId,
            string companyName,
            string requestUserId,
            string requestUserName,
            string approvedByUserId,
            string approvedByUserName)
        {
            CompanyId = companyId;
            CompanyName = companyName;
            RequestUserId = requestUserId;
            RequestUserName = requestUserName;
            ApprovedByUserId = approvedByUserId;
            ApprovedByUserName = approvedByUserName;
        }
    }
}

