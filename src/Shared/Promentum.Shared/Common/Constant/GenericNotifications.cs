using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Common.Constant
{
    public static class GenericNotifications
    {
        public const string WelcomeGreeting = "Welcome to Promentum";
        public const string InvitationRequest = "{0} has sent you an invite to chat.";
        public const string MessageReceived = "{0} has sent you a new message.";
        public const string AdvisorAssignedTitle = "Advisor Assigned";
        public const string AdvisorAssigned = "You have been assigned an advisor.";
    }
    public static class NetworkConstant
    {
        public const string MessageSent = "has sent you a new message.";
        public const string InvitationNotFound = "Invitation not found";
        public const string InvitationUpdatedSuccessfully = "Invitation updated successfully";
        public const string ErrorUpdatingInvitationRequest = "An error occurred while updating the invitation request with ID: {0}";
        public const string UpdatingInvitationRequest = "Updating invitation request with ID: {0}";
        public const string DeletingInvitationRequest = "Deleting invitation request with userID: {0}";
        public const string InvitationAccepted = "accepted your invite.";
        public const string InvitationRejected = "declined your invite.";

        public const string InvitationSentTitle = "Chat Invitation";
        public const string InvitationSent = "{0} has sent you an invite to chat.";
        public const string CompanyJoinRequestCreatedTitle = "Company join request";
        public const string CompanyJoinRequestCreatedDetails = "{0} sent reqeust to join your company {1} .";
        public const string CompanyJoinRequestAcceptedTitle = "Company access approved";
        public const string CompanyJoinRequestAcceptedDetails = "approved your request to join {0}.";
        public const string CompanyJoinRequestRejectedTitle = "Company join request declined";
        public const string CompanyJoinRequestRejectedDetails = "declined your request to join the company {0}.";
        public const string CompanyClaimRequestAcceptedTitle = "Company claim approved";
        public const string CompanyClaimRequestAcceptedDetails = "Your claim request for {0} has been approved.";
    }
}
