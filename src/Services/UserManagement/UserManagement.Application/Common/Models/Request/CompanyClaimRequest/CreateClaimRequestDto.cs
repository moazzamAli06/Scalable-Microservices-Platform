using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Common.Models.Request.CompanyClaimRequest
{
    public class CreateClaimRequestDto
    {
        public Guid CompanyId { get; set; }
        public Guid RequestUserId { get; set; }
    }
    public class UpdateClaimStatusDto
    {
        public ClaimRequestStatus Status { get; set; }
    }
}
