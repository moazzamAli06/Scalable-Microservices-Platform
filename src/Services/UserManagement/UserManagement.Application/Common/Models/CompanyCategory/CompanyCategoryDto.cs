using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Models.CompanyCategory
{
    public record CompanyCategoryDto
    {
        public Guid CompanyId { get; set; }
        public Guid CategoryId { get; set; }
        public string Title { get; set; }
    }

    public record CompanyCategoryRequest
    {
        public Guid? CompanyId { get; set; }
        public Guid CategoryId { get; set; }
    }

}
