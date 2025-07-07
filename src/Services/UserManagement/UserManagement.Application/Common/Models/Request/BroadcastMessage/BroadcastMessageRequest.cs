using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Common.Models.Request.BroadcastMessage
{
    public class BroadcastMessageRequest
    {
        public Guid CompanyId { get; set; }
        public string? Title { get; set; }
        public string? Message { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTimeOffset? CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
