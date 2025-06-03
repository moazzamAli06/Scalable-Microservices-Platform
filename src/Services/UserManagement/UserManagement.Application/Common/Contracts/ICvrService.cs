using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.Cvr;

namespace UserManagement.Application.Common.Contracts
{
    public interface ICvrService
    {
        Task<CvrCompanyInfo?> GetCompanyByCvrAsync(string cvrNumber);
    }
}
