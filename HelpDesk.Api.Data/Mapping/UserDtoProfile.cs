using AutoMapper;
using HelpDesk.Api.Data.Dto;
using HelpDesk.Api.Data.Models;

namespace HelpDesk.Api.Data.Mapping
{
    public class UserDtoProfile : Profile
    {
        public UserDtoProfile()
        {
            CreateMap<UserDto, User>().ReverseMap();
        }
    }
}
