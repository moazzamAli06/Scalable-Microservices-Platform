using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Application.Common.Dtos
{
    public class ConnectDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid ConnecetedUserId { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
}
