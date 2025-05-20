using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Dtos.Request
{
    public class ProfileField
    {
        public Guid UserId { get; set; }
        public SensitiveProfileFields SensitiveProfileFields { get; set; }
        public Visibility Status { get; set; }
    }
}
