using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subscription.Domain.Entities
{
    public class SubscriptionPlan : BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int DurationInDays { get; set; }
		public virtual ICollection<UserSubscription> UserSubscriptions { get; set; }
		public virtual ICollection<Invoice> Invoices { get; set; }
	}
}
