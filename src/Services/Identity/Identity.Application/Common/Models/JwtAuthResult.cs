using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Identity.Application.Common.Models
{
	public class JwtAuthResult
	{
		[JsonPropertyName("accessToken")]
		public string AccessToken { get; set; } = string.Empty;

		[JsonPropertyName("refreshToken")]
		public RefreshToken RefreshToken { get; set; } = new();
	}
	public class RefreshToken
	{
		[JsonPropertyName("username")]
		public string UserName { get; set; } = string.Empty;

		[JsonPropertyName("tokenString")]
		public string TokenString { get; set; } = string.Empty;
		[JsonPropertyName("createdAt")]
		public DateTime CreatedAt { get; set; }

		[JsonPropertyName("expireAt")]
		public DateTime ExpireAt { get; set; }
	}
}
