using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Application.Common.Models
{
	public class LoginResult
	{
		/// <summary>
		/// The JWT token if the login attempt is successful, or NULL if not
		/// </summary>
		public string? AccessToken { get; set; }
		/// <summary>
		/// The JWT refresh token if the login attempt is successful, or NULL if not
		/// </summary>
		public string? RefreshToken { get; set; }
	}
}
