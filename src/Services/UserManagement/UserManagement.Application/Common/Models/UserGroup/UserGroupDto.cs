using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Models.UserGroup
{
    public record UserGroupDto
    {
        public Guid UserId { get; set; }
        public Guid GroupId { get; set; }
    }
}
