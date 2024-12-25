using AutoMapper;
using Network.Application.Common.Dtos;
using Network.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Network.Application.Common.Mapping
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

            CreateMap<Connect, ConnectDto>()
                .ForMember(des => des.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(des => des.ConnecetedUserId, opt => opt.MapFrom(src => src.ConnecetedUserId))
                .ForMember(des => des.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(des => des.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ReverseMap();

            CreateMap<InvitationRequest, InvitationRequestDto>()
                .ForMember(des => des.SenderId, opt => opt.MapFrom(src => src.SenderId))
                .ForMember(des => des.ReceiverId, opt => opt.MapFrom(src => src.ReceiverId))
                .ForMember(des => des.RequestDate, opt => opt.MapFrom(src => src.RequestDate))
                .ForMember(des => des.IsAccepted, opt => opt.MapFrom(src => src.IsAccepted))
                .ReverseMap();

            CreateMap<InvitationRequestDto, InvitationRequest>()
                .ForMember(des => des.SenderId, opt => opt.MapFrom(src => src.SenderId))
                .ForMember(des => des.ReceiverId, opt => opt.MapFrom(src => src.ReceiverId))
                .ForMember(des => des.RequestDate, opt => opt.MapFrom(src => src.RequestDate))
                .ForMember(des => des.IsAccepted, opt => opt.MapFrom(src => src.IsAccepted))
                .ReverseMap();

            CreateMap<Message, MessageDto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.ReceiverId, opt => opt.MapFrom(src => src.ReceiverId))
                .ForMember(des => des.SenderId, opt => opt.MapFrom(src => src.SenderId))
                .ForMember(des => des.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(des => des.MessageText, opt => opt.MapFrom(src => src.MessageText))
                .ForMember(des => des.IsRead, opt => opt.MapFrom(src => src.IsRead))
                .ReverseMap();
            CreateMap<MessageDto, Message>()
                .ForMember(des => des.ReceiverId, opt => opt.MapFrom(src => src.ReceiverId))
                .ForMember(des => des.SenderId, opt => opt.MapFrom(src => src.SenderId))
                .ForMember(des => des.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(des => des.MessageText, opt => opt.MapFrom(src => src.MessageText))
                .ForMember(des => des.IsRead, opt => opt.MapFrom(src => src.IsRead))
                .ReverseMap();
        }
    }
}
