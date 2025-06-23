using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Models.Request.BusinessPartner
{
    public record BusinessPartnerRequestDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Status { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
    }
}
