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
            CreateMap<Connect, ConnectDto>().ReverseMap();
            CreateMap<InvitationRequest, InvitationRequestDto>().ReverseMap();
            CreateMap<Message, MessageDto>().ReverseMap();
        }
    }
}
