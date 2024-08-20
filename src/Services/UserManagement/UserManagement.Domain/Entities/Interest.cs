using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Entities
{
    public class Interest
    {
        [Key]
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        public virtual ICollection<UserInterest> UserInterests { get; set; }
    }
}
