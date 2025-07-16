using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Models.Cvr
{
    public class ApiOwners
    {
        public string Name { get; set; }
    }

    public class ApipPoductionunits
    {
        public int Pno { get; set; }
        public bool Main { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Zipcode { get; set; }
        public string City { get; set; }
        public string Cityname { get; set; }
        public bool Protected { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Fax { get; set; }
        public string Startdate { get; set; }
        public string Enddate { get; set; }
        public object Employees { get; set; }
        public string Addressco { get; set; }
        public int Industrycode { get; set; }
        public string Industrydesc { get; set; }
        public int Companycode { get; set; }
        public string Companydesc { get; set; }
        public string Creditstartdate { get; set; }
        public int? Creditstatus { get; set; }
        public bool Creditbankrupt { get; set; }
    }

    public class ApiResult
    {
        public int VAT { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Zipcode { get; set; }
        public string City { get; set; }
        public string Cityname { get; set; }
        public bool Protected { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Fax { get; set; }
        public string Startdate { get; set; }
        public string Enddate { get; set; }
        public int? Employees { get; set; }
        public string Addressco { get; set; }
        public int? Industrycode { get; set; }
        public string Industrydesc { get; set; }
        public int? Companycode { get; set; }
        public string Companydesc { get; set; }
        public string Creditstartdate { get; set; }
        public int? Creditstatus { get; set; }
        public bool Creditbankrupt { get; set; }
        public ApiOwners[] Owners { get; set; }
        public ApipPoductionunits[] Productionunits { get; set; }
        public int T { get; set; }
        public int Version { get; set; }
    }
}
