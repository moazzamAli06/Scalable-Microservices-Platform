using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Models.Request.CompanyFavourite
{
    public class CompanyFavouriteRequest
    {
        public Guid CompanyId { get; set; }
        public Guid UserId { get; set; }
        public bool IsFavourite { get; set; }
    }
}
