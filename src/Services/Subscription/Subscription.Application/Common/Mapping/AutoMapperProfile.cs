using AutoMapper;
using Subscription.Application.Common.Dtos;
using Subscription.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Subscription.Application.Common.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<SubscriptionPlan, SubscriptionPlanDto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(des => des.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(des => des.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.ModifiedBy, opt => opt.MapFrom(src => src.ModifiedBy))
                .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedOn))
                .ForMember(des => des.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(des => des.DurationInDays, opt => opt.MapFrom(src => src.DurationInDays))
                .ReverseMap();

            CreateMap<SubscriptionPlanDto, SubscriptionPlan>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(des => des.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(des => des.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.ModifiedBy, opt => opt.MapFrom(src => src.ModifiedBy))
                .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedOn))
                .ForMember(des => des.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(des => des.DurationInDays, opt => opt.MapFrom(src => src.DurationInDays))
                .ReverseMap();

            CreateMap<Promentum.Shared.utility.SubscriptionPlanDto, SubscriptionPlanDto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(des => des.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(des => des.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.ModifiedBy, opt => opt.MapFrom(src => src.ModifiedBy))
                .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedOn))
                .ForMember(des => des.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(des => des.DurationInDays, opt => opt.MapFrom(src => src.DurationInDays))
                .ReverseMap();

            CreateMap<SubscriptionPlanDto, Promentum.Shared.utility.SubscriptionPlanDto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(des => des.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(des => des.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.ModifiedBy, opt => opt.MapFrom(src => src.ModifiedBy))
                .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedOn))
                .ForMember(des => des.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(des => des.DurationInDays, opt => opt.MapFrom(src => src.DurationInDays))
                .ReverseMap();

            CreateMap<UserSubscription, UserSubscriptionDto>()
                .ForMember(des => des.PlanId, opt => opt.MapFrom(src => src.PlanId))
                .ForMember(des => des.RequestedPlanId, opt => opt.MapFrom(src => src.RequestedPlanId))
                .ForMember(des => des.UserId, opt => opt.MapFrom(src => src.UserId))
                .ReverseMap();

            CreateMap<UserSubscriptionDto, UserSubscription>()
                .ForMember(des => des.PlanId, opt => opt.MapFrom(src => src.PlanId))
                .ForMember(des => des.RequestedPlanId, opt => opt.MapFrom(src => src.RequestedPlanId))
                .ForMember(des => des.UserId, opt => opt.MapFrom(src => src.UserId))
                .ReverseMap();

            CreateMap<UserSubscriptionDto, Promentum.Shared.utility.UserSubscriptionDto>()
                .ForMember(des => des.PlanId, opt => opt.MapFrom(src => src.PlanId))
                .ForMember(des => des.UserId, opt => opt.MapFrom(src => src.UserId))
                .ReverseMap();

            CreateMap<Promentum.Shared.utility.UserSubscriptionDto, UserSubscriptionDto>()
               .ForMember(des => des.PlanId, opt => opt.MapFrom(src => src.PlanId))
               .ForMember(des => des.UserId, opt => opt.MapFrom(src => src.UserId))
               .ReverseMap();
        }
    }
}
