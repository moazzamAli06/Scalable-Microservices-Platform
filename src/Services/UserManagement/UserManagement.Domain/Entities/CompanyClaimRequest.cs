using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Entities
{
    public class CompanyClaimRequest
    {
        public Guid CompanyId { get; set; }
        public Guid RequestUserId { get; set; }
        public ClaimRequestStatus Status { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public virtual Company Company { get; set; }
        [ForeignKey(nameof(RequestUserId))]
        public virtual User User { get; set; }

    }
    public enum ClaimRequestStatus
    {
        Pending,
        Accepted,
        Rejected
    }
}
