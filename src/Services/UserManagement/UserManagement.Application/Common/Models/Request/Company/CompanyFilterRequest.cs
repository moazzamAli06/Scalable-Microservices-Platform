using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.Company;

namespace UserManagement.Application.Common.Models.Request.Company
{
    public class CompanyFilterRequest
    {
        public Guid? UserId { get; set; }
        public List<Guid> CategoryIds { get; set; } = new List<Guid>();
        public List<Guid> IndustryIds { get; set; } = new List<Guid>();
        public InvestmentStage? InvestmentStage { get; set; }
        public InvestmentSize? InvestmentSize { get; set; }
        public InvestmentPreference? InvestmentPreference { get; set; }
        public string SearchQuery { get; set; }
        public bool OnlyFavourites { get; set; } = false;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public SortbyOrder SortBy { get; set; }
    }

    public enum SortbyOrder
    {
        AlphabeticAsc,
        AlphabeticDesc,
        RecentlyAdded
    }
}
