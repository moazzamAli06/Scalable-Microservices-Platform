using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Common.Models.AssociatedUser
{
    public class AssociatedUserDto
    {
        public Guid UserId { get; set; }
        public Guid CompanyId { get; set; }
        public AssociatedUserType AssociatedUserType { get; set; }
    }
}
