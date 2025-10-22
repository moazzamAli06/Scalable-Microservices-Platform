using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Entities
{
    public class CompanyJoinRequest
    {
        public Guid CompanyId { get; set; }
        public Guid RequestUserId { get; set; }
        public JoinRequestStatus Status { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public virtual Company Company { get; set; }
        [ForeignKey(nameof(RequestUserId))]
        public virtual User User { get; set; }
    }
    public enum JoinRequestStatus
    {
        Pending,
        Accepted,
        Rejected
    }
}
