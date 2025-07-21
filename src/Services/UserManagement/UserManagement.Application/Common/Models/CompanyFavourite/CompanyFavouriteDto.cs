using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Models.CompanyFavourite
{
    public class CompanyFavouriteDto
    {
        public Guid CompanyId { get; set; }
        public Guid UserId { get; set; }
    }
}
