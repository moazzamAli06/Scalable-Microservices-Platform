using System;
using System.Collections.Generic;

namespace Promentum.Shared.Settings
{
    /// <summary>
    /// JWT configuration settings used across microservices
    /// </summary>
    public class JwtSettings
    {
        public string Issuer { get; set; } = string.Empty;
        public List<string> Audience { get; set; } = new List<string>();
        public string SecurityKey { get; set; } = string.Empty;
        public int AccessTokenExpiryMinutes { get; set; }
        public int RefreshTokenExpiryDays { get; set; }
    }
}

