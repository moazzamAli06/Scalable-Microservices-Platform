using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Domain.Entities
{
    public class User:BaseEntity
    {
        public string Email { get; set; }
        public string Name { get; set; }

        //public virtual ICollection<Notification> SentNotifications { get; set; } = new List<Notification>();
        //public virtual ICollection<Notification> ReceivedNotifications { get; set; } = new List<Notification>();
    }
}
