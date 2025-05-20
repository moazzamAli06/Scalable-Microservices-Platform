using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Domain.Entities
{
    public class Group:BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid CreatedById { get; set; }
        public virtual User CreatedBy { get; set; }
        public virtual ICollection<GroupMember> Members { get; set; }
        public virtual ICollection<GroupMessage> Messages { get; set; }
    }
}
