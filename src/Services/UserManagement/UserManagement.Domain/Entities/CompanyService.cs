using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Entities
{
    public class CompanyService
    {
        public Guid CompanyId { get; set; }
        public Guid ServiceId { get; set; }
        public Guid IndustryId { get; set; }
        [ForeignKey(nameof(CompanyId))]
        public virtual Company Company { get; set; }
        [ForeignKey(nameof(ServiceId))]
        public virtual Service Service { get; set; }
        [ForeignKey(nameof(IndustryId))]
        public virtual Industry Industry { get; set; }

    }
}
