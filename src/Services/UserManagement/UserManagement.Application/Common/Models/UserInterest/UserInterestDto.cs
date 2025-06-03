using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Models.UserInterest
{
    public record UserInterestDto
    {
        public Guid UserId { get; set; }
        public Guid InterestId { get; set; }
    }

}
