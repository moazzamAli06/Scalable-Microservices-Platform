using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subscription.Domain.Entities
{
	public class UserSubscription
	{
        public Guid UserId { get; set; }
		public Guid PlanId { get; set; }
        public Guid RequestedPlanId { get; set; }
        [ForeignKey(nameof(UserId))]
		public virtual ApplicationUser User { get; set; }
		[ForeignKey(nameof(PlanId))]
        public virtual SubscriptionPlan SubscriptionPlan { get; set; }
    }
}
