using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Models.Service
{
    public record ServiceDto
    {
        public Guid Id { get; set; }
        public Guid IndustryId { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
    }
}
