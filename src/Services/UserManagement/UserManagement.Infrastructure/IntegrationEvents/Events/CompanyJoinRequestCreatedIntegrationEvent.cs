using EventBus.Events;

namespace UserManagement.Infrastructure.IntegrationEvents.Events
{
    public record CompanyJoinRequestCreatedIntegrationEvent : IntegrationEvent
    {
        public string CompanyId { get; }
        public string CompanyName { get; }
        public string RequestUserId { get; }
        public string RequestUserName { get; }
        public IList<ApproverDto> Approvers { get; init; } = Array.Empty<ApproverDto>();

        public CompanyJoinRequestCreatedIntegrationEvent(
            string companyId,
            string companyName,
            string requestUserId,
            string requestUserName,
            IEnumerable<ApproverDto> approvers)
        {
            CompanyId = companyId;
            CompanyName = companyName;
            RequestUserId = requestUserId;
            RequestUserName = requestUserName;
            Approvers = approvers.ToList();
        }
    }
    public record ApproverDto(string UserId, string UserName);
}

