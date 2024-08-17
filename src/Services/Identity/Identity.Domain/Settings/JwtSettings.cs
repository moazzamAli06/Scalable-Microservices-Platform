using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Domain.Settings
{
	public class JwtSettings
	{
		public string Issuer { get; set; }
		public List<string> Audience { get; set; }
		public string SecurityKey { get; set; }
		public int AccessTokenExpiryMinutes { get; set; }
		public int RefreshTokenExpiryDays { get; set; }
	}
}
