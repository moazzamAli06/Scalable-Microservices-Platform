using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.Cvr;
using UserManagement.Application.Common.Models.Response.Company;

namespace UserManagement.Application.Common.Contracts
{
    public interface ICvrService
    {
        Task<CompanyResponse> GetCompanyByCvrAsync(string cvrNumber);
    }
}
