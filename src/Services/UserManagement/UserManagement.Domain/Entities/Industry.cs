using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Entities
{
    public class Industry
    {
        [Key]
        public Guid Id { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ICollection<Service> Serivces { get; set; }
        public virtual ICollection<CompanyIndustry> CompanyIndustries { get; set; }
    }
}
