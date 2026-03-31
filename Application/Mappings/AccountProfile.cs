using AutoMapper;
using BillingERP.Application.DTOs;
using BillingERP.Domain.Entities;

namespace BillingERP.Application.Mappings
{
    public class AccountProfile : Profile
    {
        public AccountProfile()
        {
            // Entity to DTO
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.ConfirmPassword, opt => opt.Ignore());

            // DTO to Entity
            CreateMap<UserDto, User>()
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());
        }
    }
}

