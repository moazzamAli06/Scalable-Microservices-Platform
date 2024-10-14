using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Entities
{
    public class Service
    {
        [Key]
        public Guid Id { get; set; }
        public Guid IndustryId { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        [ForeignKey(nameof(IndustryId))]
        public virtual Industry Industry { get; set; }
        public virtual ICollection<CompanyService> CompanyServices { get; set; }
    }
}
