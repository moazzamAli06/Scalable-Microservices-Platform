using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Entities
{
    public class BroadcastMessage
    {
        [Key]
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public string? Title { get; set; }
        public string? Message { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTimeOffset? CreatedOn { get; set; } = DateTime.UtcNow;
        [ForeignKey(nameof(CompanyId))]
        public virtual Company Company { get; set; }
    }
}
