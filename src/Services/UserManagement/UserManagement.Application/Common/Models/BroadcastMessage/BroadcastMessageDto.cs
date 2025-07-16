using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Models.BroadcastMessage
{
    public class BroadcastMessageDto
    {
        public Guid Id { get; set; }
        public Guid? CompanyId { get; set; }
        public string? Title { get; set; }
        public string? Message { get; set; }
        public bool IsEntrepreneur { get; set; }
        public bool IsAdvisor { get; set; }
        public bool IsInvestor { get; set; }
        public bool IsPremium { get; set; }
        public bool IsFreemium { get; set; }
        public bool IsStarter { get; set; }
        public bool IsAdvanced { get; set; }
        public bool IsIntensive { get; set; }
        public bool IsMobileUser { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTimeOffset? CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
