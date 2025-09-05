using System.Reflection.Metadata.Ecma335;

namespace Web.Promentum.HttpAggregator.Models
{
    public class UserProfileCollection
    {
        public UserProfileData UserInfo { get; set; }
        public List<UserInterestDto> UserInterests { get; set; }
        public List<InterestData> Interests { get; set; }
        public List<IndustryData> Industries { get; set; }
        public PagedResponse<CompanyProfileData> BusinessCompanies { get; set; }
        public CompanyProfileData? HoldingCompany { get; set; }
    }
}
