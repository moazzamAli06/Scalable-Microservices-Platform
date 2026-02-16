using AutoMapper;
using Notification.Application.Common.Dtos;
using Notification.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Notification.Application.Common.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<User, UserDto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
                .ReverseMap();

            CreateMap<UserDto, User>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Name))
                .ReverseMap();

            CreateMap<Notification.Domain.Entities.Notification, NotificationDto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.SenderId, opt => opt.MapFrom(src => src.SenderId))
                .ForMember(des => des.ReceiverId, opt => opt.MapFrom(src => src.ReceiverId))
                .ForMember(des => des.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(des => des.Type, opt => opt.MapFrom(src => src.Type))
                .ForMember(des => des.Details, opt => opt.MapFrom(src => src.Details))
                .ForMember(des => des.RelatedEntityId, opt => opt.MapFrom(src => src.RelatedEntityId))
                .ForMember(des => des.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(des => des.IsRead, opt => opt.MapFrom(src => src.IsRead))
                .ForMember(des => des.ModifiedBy, opt => opt.MapFrom(src => src.ModifiedBy))
                .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedOn))
                .ReverseMap();

            CreateMap<NotificationDto, Notification.Domain.Entities.Notification>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.SenderId, opt => opt.MapFrom(src => src.SenderId))
                .ForMember(des => des.ReceiverId, opt => opt.MapFrom(src => src.ReceiverId))
                .ForMember(des => des.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(des => des.Type, opt => opt.MapFrom(src => src.Type))
                .ForMember(des => des.Details, opt => opt.MapFrom(src => src.Details))
                .ForMember(des => des.RelatedEntityId, opt => opt.MapFrom(src => src.RelatedEntityId))
                .ForMember(des => des.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreatedOn))
                .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(des => des.IsRead, opt => opt.MapFrom(src => src.IsRead))
                .ForMember(des => des.ModifiedBy, opt => opt.MapFrom(src => src.ModifiedBy))
                .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedOn))
                .ReverseMap();
        }
    }
}
