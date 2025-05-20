using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Application.Common.Dtos
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public Guid? AdvisorId { get; set; }
        public string LastMessage { get; set; }
        public Guid? LastMessageSenderId { get; set; }
        public int UnreadMessageCount { get; set; }

        public DateTimeOffset? CreatedOn { get; set; }
        public DateTimeOffset? LastConversationTime { get; set; }
        public UserStatus? Status { get; set; }
    }

    public enum UserStatus
    {
        NotConnected,
        Connected,
        Invited,
        Inviter
    }
}
