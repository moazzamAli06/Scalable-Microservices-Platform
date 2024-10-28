using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Entities
{
	public class BaseEntity
	{
		[Key]
		public Guid Id { get; set; }
		public Guid? CreatedBy { get; set; }
		public DateTimeOffset? CreatedOn { get; set; } = DateTime.UtcNow;
        public Guid? ModifiedBy { get; set; }
		public DateTimeOffset? ModifiedOn { get; set; } = DateTime.UtcNow;
		public bool IsDeleted { get; set; } = false;
	}
}
