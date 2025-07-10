using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Common.Models.CompanyClaimRequest
{
    public class CompanyClaimRequestDto
    {
        public Guid CompanyId { get; set; }
        public Guid RequestUserId { get; set; }
        public ClaimRequestStatus Status { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
    }
}
