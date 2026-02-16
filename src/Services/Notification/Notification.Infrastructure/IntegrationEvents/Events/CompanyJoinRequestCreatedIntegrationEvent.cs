using EventBus.Events;

namespace Notification.Infrastructure.IntegrationEvents.Events
{
    public record CompanyJoinRequestCreatedIntegrationEvent : IntegrationEvent
    {
        public string CompanyId { get; }
        public string CompanyName { get; }
        public string RequestUserId { get; }
        public string RequestUserName { get; }
        public IList<ApproverDto> Approvers { get; init; } = new List<ApproverDto>();

        public CompanyJoinRequestCreatedIntegrationEvent(
            string companyId,
            string companyName,
            string requestUserId,
            string requestUserName,
            IList<ApproverDto> approvers)
        {
            CompanyId = companyId;
            CompanyName = companyName;
            RequestUserId = requestUserId;
            RequestUserName = requestUserName;
            Approvers = approvers;
        }
    }
    public record ApproverDto(string UserId, string UserName);
}

