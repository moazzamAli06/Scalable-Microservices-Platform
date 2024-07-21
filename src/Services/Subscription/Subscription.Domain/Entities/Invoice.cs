using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subscription.Domain.Entities
{
	public class Invoice
	{
		[Key]
		public Guid Id { get; set; }
		public Guid UserId { get; set; }
		public Guid SubscriptionPlanId { get; set; }
		public DateTime CreatedAt { get; set; }
		public DateTime DueDate { get; set; }
		public decimal Amount { get; set; }
		[ForeignKey(nameof(UserId))]
        public virtual ApplicationUser User { get; set; }
		[ForeignKey(nameof(SubscriptionPlanId))]
		public virtual SubscriptionPlan Plan { get; set; }
    }
}
