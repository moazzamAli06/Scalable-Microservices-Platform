using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Domain.Entities
{
    public class GroupMessage : BaseEntity
    {
        public string Content { get; set; }
        public DateTime SentAt { get; set; }

        public Guid GroupId { get; set; }
        public virtual Group Group { get; set; }

        public Guid SenderId { get; set; }
        public virtual User Sender { get; set; }
    }
}
