using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Entities
{
    public class AssociatedUser : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid CompanyId { get; set; }
        public AssociatedUserType AssociatedUserType { get; set; }
        public string? Position { get; set; }
        public bool IsDefault { get; set; } = false;
        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; }
        [ForeignKey(nameof(CompanyId))]
        public virtual Company Company { get; set; }
    }

    public enum AssociatedUserType
    {
        SuperAdmin = 0,
        Admin = 1,
        Member = 2,
        Contributor = 3,
        All = 4,
        Pending = 5,

    }
}
