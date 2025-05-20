using Network.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        // Self-referencing relationship for advisor
        public Guid? AdvisorId { get; set; }
        public virtual User Advisor { get; set; }
        public virtual ICollection<User> Advisees { get; set; } = new List<User>();
        public virtual ICollection<Connect> ConnectedUsers { get; set; }
        public virtual ICollection<Message> SentMessages { get; set; }
        public virtual ICollection<Message> ReceivedMessages { get; set; }
        public virtual ICollection<InvitationRequest> SentInvitationRequests { get; set; }
        public virtual ICollection<InvitationRequest> ReceivedInvitationRequests { get; set; }

        public virtual ICollection<Group> CreatedGroups { get; set; }
        public virtual ICollection<GroupMember> GroupMemberships { get; set; }
    }
}
