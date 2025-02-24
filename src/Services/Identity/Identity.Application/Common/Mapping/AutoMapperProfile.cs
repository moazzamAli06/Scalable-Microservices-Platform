using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Application.Common.Models.Response;
using Identity.Domain.Entities;
using Identity.Application.Common.Models;

namespace Identity.Application.Common.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Identity.Domain.Entities.ApplicationUser, UserDto>()
                .ForMember(des => des.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(des => des.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(des => des.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(des => des.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(des => des.CreatedOn, opt => opt.MapFrom(src => src.CreateAt))
                .ForMember(des => des.ModifiedBy, opt => opt.MapFrom(src => src.ModifiedBy))
                .ForMember(des => des.ModifiedOn, opt => opt.MapFrom(src => src.ModifiedAt))
                .ReverseMap();
        }
    }
}
