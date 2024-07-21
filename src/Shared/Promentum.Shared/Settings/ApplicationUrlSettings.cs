using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Settings
{
	public class ApplicationUrlSettings
	{
		public string IdentityService { get; set; }
		public string ClientApplication { get; set; }
		public string SubscriptionApiService { get; set; }
		public string ResourceApiService { get; set; }
		public string AggregateGateway { get; set; }
	}
}
