using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Models.Cvr
{
    public class CvrCompanyInfo
    {
        public long Vat { get; set; } // changed from string to long
        public string Name { get; set; }
        public string Address { get; set; }
        public string Zipcode { get; set; }
        public string City { get; set; }
        public bool Protected { get; set; } // fixed reserved keyword
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Fax { get; set; }
        public string Startdate { get; set; }
        public string Enddate { get; set; }
        public int? Employees { get; set; } // changed from string
        public string Addressco { get; set; }
        public int Industrycode { get; set; }
        public string Industrydesc { get; set; }
        public int Companycode { get; set; }
        public string Companydesc { get; set; }
        public string Creditstartdate { get; set; }
        public bool Creditbankrupt { get; set; }
        public int? Creditstatus { get; set; }

        public List<ApiOwner> Owners { get; set; }
        public List<ApiProductionUnit> Productionunits { get; set; }

        public int T { get; set; }
        public int Version { get; set; }
    }
    public class ApiOwner
    {
        public string Name { get; set; }
    }

    public class ApiProductionUnit
    {
        public long Pno { get; set; } // changed from string to long
        public bool Main { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Zipcode { get; set; }
        public string City { get; set; }
        public bool Protected { get; set; } // again, C# keyword workaround
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Fax { get; set; }
        public string Startdate { get; set; }
        public string Enddate { get; set; }
        public string Employees { get; set; } // string here, because in productionunits it can be "10-19"
        public string Addressco { get; set; }
        public int Industrycode { get; set; }
        public string Industrydesc { get; set; }
        public int? Companycode { get; set; }
        public string Companydesc { get; set; }
        public string Creditstartdate { get; set; }
        public int? Creditstatus { get; set; }
        public bool Creditbankrupt { get; set; }
    }
}
