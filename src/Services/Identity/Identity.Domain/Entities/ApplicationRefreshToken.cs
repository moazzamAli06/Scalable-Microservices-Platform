using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Domain.Entities
{
	[Table("AspNetRefreshToken")]
	public class ApplicationRefreshToken
	{
		[Key]
        public Guid Id { get; set; } = Guid.NewGuid();
		
		public Guid UserId { get; set; }
        public string Token { get; set; } = string.Empty;
		public DateTimeOffset? Expires { get; set; }
		public bool IsExpired => DateTime.UtcNow >= Expires;
		public DateTimeOffset Created { get; set; }
		public DateTimeOffset? Revoked { get; set; }
		public bool IsActive => Revoked == null && !IsExpired;
		[ForeignKey(nameof(UserId))]
		public virtual ApplicationUser ApplicationUser { get; set; }
    }
}
