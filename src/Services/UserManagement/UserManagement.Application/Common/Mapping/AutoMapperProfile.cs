using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.AssociatedUser;
using UserManagement.Application.Common.Models.BroadcastMessage;
using UserManagement.Application.Common.Models.Category;
using UserManagement.Application.Common.Models.Company;
using UserManagement.Application.Common.Models.Cvr;
using UserManagement.Application.Common.Models.CompanyCategory;
using UserManagement.Application.Common.Models.Group;
using UserManagement.Application.Common.Models.Industory;
using UserManagement.Application.Common.Models.Request.BusinessPartner;
using UserManagement.Application.Common.Models.Request.Company;
using UserManagement.Application.Common.Models.Request.User;
using UserManagement.Application.Common.Models.Response.Company;
using UserManagement.Application.Common.Models.Response.User;
using UserManagement.Application.Common.Models.Service;
using UserManagement.Application.Common.Models.User;
using UserManagement.Application.Common.Models.UserGroup;
using UserManagement.Application.Common.Models.UserInterest;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Common.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<UserManagement.Domain.Entities.User, UserDto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(des => des.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(des => des.TwitterUrl, opt => opt.MapFrom(src => src.TwitterUrl))
                .ForMember(des => des.FacebookUrl, opt => opt.MapFrom(src => src.FacebookUrl))
                .ForMember(des => des.InstaUrl, opt => opt.MapFrom(src => src.InstaUrl))
                .ForMember(des => des.LinkedInUrl, opt => opt.MapFrom(src => src.LinkedInUrl))
                .ForMember(des => des.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
                .ForMember(des => des.IsBusinessPartner, opt => opt.MapFrom(src => src.IsBusinessPartner))
                .ForMember(des => des.EmailVisibility, opt => opt.MapFrom(src => src.EmailVisibility))
                .ForMember(des => des.ProfileImageVisibility, opt => opt.MapFrom(src => src.ProfileImageVisibility))
                .ForMember(des => des.PhoneNumberVisibility, opt => opt.MapFrom(src => src.PhoneNumberVisibility))
                .ForMember(des => des.UserInterestVisibility, opt => opt.MapFrom(src => src.UserInterestVisibility))
                .ForMember(des => des.AdvisorId, opt => opt.MapFrom(src => src.AdvisorId))
                .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(des => des.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.ModifiedBy, opt => opt.MapFrom(src => src.ModifiedBy))
                .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedOn))
                .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(des => des.Bio, opt => opt.MapFrom(src => src.Bio))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.User, UserReponse>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(des => des.Headline, opt => opt.MapFrom(src => src.Headline))
                .ForMember(des => des.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(des => des.TwitterUrl, opt => opt.MapFrom(src => src.TwitterUrl))
                .ForMember(des => des.FacebookUrl, opt => opt.MapFrom(src => src.FacebookUrl))
                .ForMember(des => des.InstaUrl, opt => opt.MapFrom(src => src.InstaUrl))
                .ForMember(des => des.LinkedInUrl, opt => opt.MapFrom(src => src.LinkedInUrl))
                .ForMember(des => des.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
                .ForMember(des => des.IsBusinessPartner, opt => opt.MapFrom(src => src.IsBusinessPartner))
                .ForMember(des => des.EmailVisibility, opt => opt.MapFrom(src => src.EmailVisibility))
                .ForMember(des => des.ProfileImageVisibility, opt => opt.MapFrom(src => src.ProfileImageVisibility))
                .ForMember(des => des.PhoneNumberVisibility, opt => opt.MapFrom(src => src.PhoneNumberVisibility))
                .ForMember(des => des.UserInterestVisibility, opt => opt.MapFrom(src => src.UserInterestVisibility))
                .ForMember(des => des.AdvisorId, opt => opt.MapFrom(src => src.AdvisorId))
                .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedOn))
                .ForMember(des => des.Bio, opt => opt.MapFrom(src => src.Bio))
                .ReverseMap();

            CreateMap<UserReponse, Promentum.Shared.utility.UserDto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(des => des.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
                .ForMember(des => des.IsBusinessPartner, opt => opt.MapFrom(src => src.IsBusinessPartner))
                .ForMember(des => des.HoldingCompanyId, opt => opt.MapFrom(src => src.HoldingCompanyId))
                .ForMember(des => des.BusinessCompanyId, opt => opt.MapFrom(src => src.BusinessCompanyId))
                .ForMember(des => des.BusinessCompanyName, opt => opt.MapFrom(src => src.BusinessCompanyName))
                .ForMember(des => des.BusinessCompanyPosition, opt => opt.MapFrom(src => src.BusinessCompanyPosition))
                .ForMember(des => des.AdvisorId, opt => opt.MapFrom(src => src.AdvisorId))
                .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedOn))
                .ForMember(des => des.Bio, opt => opt.MapFrom(src => src.Bio))
                .ReverseMap();

            CreateMap<Promentum.Shared.utility.UserDto, UserReponse>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(des => des.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
                .ForMember(des => des.IsBusinessPartner, opt => opt.MapFrom(src => src.IsBusinessPartner))
                .ForMember(des => des.HoldingCompanyId, opt => opt.MapFrom(src => src.HoldingCompanyId))
                .ForMember(des => des.BusinessCompanyId, opt => opt.MapFrom(src => src.BusinessCompanyId))
                .ForMember(des => des.BusinessCompanyName, opt => opt.MapFrom(src => src.BusinessCompanyName))
                .ForMember(des => des.BusinessCompanyPosition, opt => opt.MapFrom(src => src.BusinessCompanyPosition))
                .ForMember(des => des.AdvisorId, opt => opt.MapFrom(src => src.AdvisorId))
                .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedOn))
                .ForMember(des => des.Bio, opt => opt.MapFrom(src => src.Bio))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.User, UserRequest>()
               .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
               .ForMember(des => des.Email, opt => opt.MapFrom(src => src.Email))
               .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
               .ForMember(des => des.Headline, opt => opt.MapFrom(src => src.Headline))
               .ForMember(des => des.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
               .ForMember(des => des.TwitterUrl, opt => opt.MapFrom(src => src.TwitterUrl))
               .ForMember(des => des.FacebookUrl, opt => opt.MapFrom(src => src.FacebookUrl))
               .ForMember(des => des.InstaUrl, opt => opt.MapFrom(src => src.InstaUrl))
               .ForMember(des => des.LinkedInUrl, opt => opt.MapFrom(src => src.LinkedInUrl))
               .ForMember(des => des.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
               .ForMember(des => des.IsBusinessPartner, opt => opt.MapFrom(src => src.IsBusinessPartner))
               .ForMember(des => des.EmailVisibility, opt => opt.MapFrom(src => src.EmailVisibility))
                .ForMember(des => des.ProfileImageVisibility, opt => opt.MapFrom(src => src.ProfileImageVisibility))
                .ForMember(des => des.PhoneNumberVisibility, opt => opt.MapFrom(src => src.PhoneNumberVisibility))
                .ForMember(des => des.UserInterestVisibility, opt => opt.MapFrom(src => src.UserInterestVisibility))
               .ForMember(des => des.AdvisorId, opt => opt.MapFrom(src => src.AdvisorId))
               .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
               .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
               .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedOn))
               .ForMember(des => des.Bio, opt => opt.MapFrom(src => src.Bio))
               .ReverseMap();

            CreateMap<UserDto, UserReponse>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(des => des.Headline, opt => opt.MapFrom(src => src.Headline))
                .ForMember(des => des.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(des => des.TwitterUrl, opt => opt.MapFrom(src => src.TwitterUrl))
                .ForMember(des => des.FacebookUrl, opt => opt.MapFrom(src => src.FacebookUrl))
                .ForMember(des => des.InstaUrl, opt => opt.MapFrom(src => src.InstaUrl))
                .ForMember(des => des.LinkedInUrl, opt => opt.MapFrom(src => src.LinkedInUrl))
                .ForMember(des => des.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
                .ForMember(des => des.IsBusinessPartner, opt => opt.MapFrom(src => src.IsBusinessPartner))
                .ForMember(des => des.EmailVisibility, opt => opt.MapFrom(src => src.EmailVisibility))
                .ForMember(des => des.ProfileImageVisibility, opt => opt.MapFrom(src => src.ProfileImageVisibility))
                .ForMember(des => des.PhoneNumberVisibility, opt => opt.MapFrom(src => src.PhoneNumberVisibility))
                .ForMember(des => des.AdvisorId, opt => opt.MapFrom(src => src.AdvisorId))
                .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedOn))
                .ForMember(des => des.Bio, opt => opt.MapFrom(src => src.Bio))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.Interest, InterestDto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(des => des.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.BroadcastMessage, BroadcastMessageDto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(des => des.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(des => des.IsEntrepreneur, opt => opt.MapFrom(src => src.IsEntrepreneur))
                .ForMember(des => des.IsAdvisor, opt => opt.MapFrom(src => src.IsAdvisor))
                .ForMember(des => des.IsInvestor, opt => opt.MapFrom(src => src.IsInvestor))
                .ForMember(des => des.IsPremium, opt => opt.MapFrom(src => src.IsPremium))
                .ForMember(des => des.IsFreemium, opt => opt.MapFrom(src => src.IsFreemium))
                .ForMember(des => des.IsStarter, opt => opt.MapFrom(src => src.IsStarter))
                .ForMember(des => des.IsAdvanced, opt => opt.MapFrom(src => src.IsAdvanced))
                .ForMember(des => des.IsIntensive, opt => opt.MapFrom(src => src.IsIntensive))
                .ForMember(des => des.IsMobileUser, opt => opt.MapFrom(src => src.IsMobileUser))
                .ForMember(des => des.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.Message, opt => opt.MapFrom(src => src.Message))
                .ReverseMap();

            CreateMap<BroadcastMessageDto, UserManagement.Domain.Entities.BroadcastMessage>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(des => des.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(des => des.IsEntrepreneur, opt => opt.MapFrom(src => src.IsEntrepreneur))
                .ForMember(des => des.IsAdvisor, opt => opt.MapFrom(src => src.IsAdvisor))
                .ForMember(des => des.IsInvestor, opt => opt.MapFrom(src => src.IsInvestor))
                .ForMember(des => des.IsPremium, opt => opt.MapFrom(src => src.IsPremium))
                .ForMember(des => des.IsFreemium, opt => opt.MapFrom(src => src.IsFreemium))
                .ForMember(des => des.IsStarter, opt => opt.MapFrom(src => src.IsStarter))
                .ForMember(des => des.IsAdvanced, opt => opt.MapFrom(src => src.IsAdvanced))
                .ForMember(des => des.IsIntensive, opt => opt.MapFrom(src => src.IsIntensive))
                .ForMember(des => des.IsMobileUser, opt => opt.MapFrom(src => src.IsMobileUser))
                .ForMember(des => des.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.Message, opt => opt.MapFrom(src => src.Message))
                .ReverseMap();

            CreateMap<Models.CompanyFavourite.CompanyFavouriteDto, UserManagement.Domain.Entities.CompanyFavourite>()
                .ForMember(des => des.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(des => des.UserId, opt => opt.MapFrom(src => src.UserId))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.CompanyFavourite, Models.CompanyFavourite.CompanyFavouriteDto>()
                .ForMember(des => des.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(des => des.UserId, opt => opt.MapFrom(src => src.UserId))
                .ReverseMap();

            CreateMap<Models.Claim.CompanyClaimRequestDto, UserManagement.Domain.Entities.CompanyClaimRequest>()
                .ForMember(des => des.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(des => des.RequestUserId, opt => opt.MapFrom(src => src.RequestUserId))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.Status, opt => opt.MapFrom(src => src.Status))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.CompanyClaimRequest, Models.Claim.CompanyClaimRequestDto>()
                .ForMember(des => des.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(des => des.RequestUserId, opt => opt.MapFrom(src => src.RequestUserId))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.Status, opt => opt.MapFrom(src => src.Status))
                .ReverseMap();

            CreateMap<AssociatedUserDto, UserManagement.Domain.Entities.AssociatedUser>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(des => des.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.ModifiedBy, opt => opt.MapFrom(src => src.ModifiedBy))
                .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedOn))
                .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(des => des.AssociatedUserType, opt => opt.MapFrom(src => src.AssociatedUserType))
                .ForMember(des => des.UserId, opt => opt.MapFrom(src => src.UserId))
                .ReverseMap();

            CreateMap<ApiResult, CompanyResponse>()
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(des => des.CvrNumber, opt => opt.MapFrom(src => src.VAT))
                .ForMember(des => des.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(des => des.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                .ForMember(des => des.City, opt => opt.MapFrom(src => src.City))
                .ForMember(des => des.Zipcode, opt => opt.MapFrom(src => src.Zipcode))
                .ForMember(des => des.Address, opt => opt.MapFrom(src => src.Address))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.AssociatedUser, AssociatedUserDto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(des => des.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.ModifiedBy, opt => opt.MapFrom(src => src.ModifiedBy))
                .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedOn))
                .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(des => des.AssociatedUserType, opt => opt.MapFrom(src => src.AssociatedUserType))
                .ForMember(des => des.UserId, opt => opt.MapFrom(src => src.UserId))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.Industry, IndustryDto>()
                 .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(des => des.Services, opt => opt.MapFrom(src => src.Serivces))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.Service, ServiceDto>()
                 .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.Group, GroupDto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
               .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
               .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
               .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
               .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.Category, CategoryDto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
               .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
               .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
               .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
               .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.BusinessPartnerRequest, BusinessPartnerRequestDto>()
               .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
              .ForMember(des => des.UserId, opt => opt.MapFrom(src => src.UserId))
              .ForMember(des => des.Status, opt => opt.MapFrom(src => src.Status))
              .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
              .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.CompanyService, CompanyServiceDto>()
                .ForMember(des => des.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(des => des.ServiceId, opt => opt.MapFrom(src => src.ServiceId))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.CompanyIndustry, CompanyIndustryDto>()
                .ForMember(des => des.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(des => des.IndustryId, opt => opt.MapFrom(src => src.IndustryId))
                .ForMember(des => des.CompanyServices, opt => opt.MapFrom(src => src.CompanyServices))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.UserGroup, UserGroupDto>()
                .ForMember(des => des.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(des => des.GroupId, opt => opt.MapFrom(src => src.GroupId))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.UserInterest, UserInterestDto>()
                .ForMember(des => des.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(des => des.InterestId, opt => opt.MapFrom(src => src.InterestId))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.CompanyCategory, CompanyCategoryDto>()
                .ForMember(des => des.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(des => des.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.Company, CompanyDto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.OwnerId, opt => opt.MapFrom(src => src.OwnerId))
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(des => des.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(des => des.CvrNumber, opt => opt.MapFrom(src => src.CvrNumber))
                .ForMember(des => des.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(des => des.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
                .ForMember(des => des.Position, opt => opt.MapFrom(src => src.Position))
                .ForMember(des => des.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(des => des.Address, opt => opt.MapFrom(src => src.Address))
                .ForMember(des => des.Zipcode, opt => opt.MapFrom(src => src.Zipcode))
                .ForMember(des => des.City, opt => opt.MapFrom(src => src.City))
                .ForMember(des => des.Country, opt => opt.MapFrom(src => src.Country))
                .ForMember(des => des.WebsiteUrl, opt => opt.MapFrom(src => src.WebsiteUrl))
                .ForMember(des => des.CompanyType, opt => opt.MapFrom(src => src.CompanyType))
                .ForMember(des => des.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.ModifiedBy, opt => opt.MapFrom(src => src.ModifiedBy))
                .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedOn))
                .ForMember(des => des.IsPublished, opt => opt.MapFrom(src => src.IsPublished))
                .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(des => des.CompanyIndustries, opt => opt.MapFrom(src => src.CompanyIndustries))
                .ForMember(des => des.InvestmentStage, opt => opt.MapFrom(src => src.InvestmentStage))
                .ForMember(des => des.InvestmentSize, opt => opt.MapFrom(src => src.InvestmentSize))
                .ForMember(des => des.InvestmentPreference, opt => opt.MapFrom(src => src.InvestmentPreference))
                .ReverseMap();

            CreateMap<CreateCompanyRequest, UserManagement.Domain.Entities.Company>()
                .ForMember(des => des.OwnerId, opt => opt.MapFrom(src => src.OwnerId))
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(des => des.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(des => des.CvrNumber, opt => opt.MapFrom(src => src.CvrNumber))
                .ForMember(des => des.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(des => des.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
                .ForMember(des => des.Position, opt => opt.MapFrom(src => src.Position))
                .ForMember(des => des.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(des => des.Address, opt => opt.MapFrom(src => src.Address))
                .ForMember(des => des.Zipcode, opt => opt.MapFrom(src => src.Zipcode))
                .ForMember(des => des.City, opt => opt.MapFrom(src => src.City))
                .ForMember(des => des.Country, opt => opt.MapFrom(src => src.Country))
                .ForMember(des => des.WebsiteUrl, opt => opt.MapFrom(src => src.WebsiteUrl))
                .ForMember(des => des.CompanyType, opt => opt.MapFrom(src => src.CompanyType))
                .ForMember(des => des.CompanyIndustries, opt => opt.MapFrom(src => src.CompanyIndustries))
                .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(des => des.IsPublished, opt => opt.MapFrom(src => src.IsPublished))
                .ReverseMap();

            CreateMap<UpdateCompanyRequest, UserManagement.Domain.Entities.Company>()
                .ForMember(des => des.OwnerId, opt => opt.MapFrom(src => src.OwnerId))
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(des => des.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(des => des.CvrNumber, opt => opt.MapFrom(src => src.CvrNumber))
                .ForMember(des => des.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(des => des.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
                .ForMember(des => des.Position, opt => opt.MapFrom(src => src.Position))
                .ForMember(des => des.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(des => des.Address, opt => opt.MapFrom(src => src.Address))
                .ForMember(des => des.Zipcode, opt => opt.MapFrom(src => src.Zipcode))
                .ForMember(des => des.City, opt => opt.MapFrom(src => src.City))
                .ForMember(des => des.Country, opt => opt.MapFrom(src => src.Country))
                .ForMember(des => des.WebsiteUrl, opt => opt.MapFrom(src => src.WebsiteUrl))
                .ForMember(des => des.CompanyType, opt => opt.MapFrom(src => src.CompanyType))
                .ForMember(des => des.CompanyIndustries, opt => opt.MapFrom(src => src.CompanyIndustries))
                .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(des => des.IsPublished, opt => opt.MapFrom(src => src.IsPublished))
                .ReverseMap();

            CreateMap<UserManagement.Domain.Entities.Company, CompanyResponse>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.OwnerId, opt => opt.MapFrom(src => src.OwnerId))
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(des => des.CvrNumber, opt => opt.MapFrom(src => src.CvrNumber))
                .ForMember(des => des.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(des => des.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(des => des.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
                .ForMember(des => des.Position, opt => opt.MapFrom(src => src.Position))
                .ForMember(des => des.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(des => des.Address, opt => opt.MapFrom(src => src.Address))
                .ForMember(des => des.Zipcode, opt => opt.MapFrom(src => src.Zipcode))
                .ForMember(des => des.City, opt => opt.MapFrom(src => src.City))
                .ForMember(des => des.Country, opt => opt.MapFrom(src => src.Country))
                .ForMember(des => des.WebsiteUrl, opt => opt.MapFrom(src => src.WebsiteUrl))
                .ForMember(des => des.CompanyType, opt => opt.MapFrom(src => src.CompanyType))
                .ForMember(des => des.CompanyIndustries, opt => opt.MapFrom(src => src.CompanyIndustries))
                .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(des => des.IsPublished, opt => opt.MapFrom(src => src.IsPublished))
                .ReverseMap();
        }
    }
}
