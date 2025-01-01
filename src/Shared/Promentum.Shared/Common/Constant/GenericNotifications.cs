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
        public const string InvitationRequestAccepted = "{0} has sent you an invite to chat.";
    }
    public static class NetworkConstant
    {
        public const string InvitationNotFound = "Invitation not found";
        public const string InvitationUpdatedSuccessfully = "Invitation updated successfully";
        public const string ErrorUpdatingInvitationRequest = "An error occurred while updating the invitation request with ID: {0}";
        public const string UpdatingInvitationRequest = "Updating invitation request with ID: {0}";
        public const string InvitationAccepted = "Invitation accepted successfully";
    }
}
