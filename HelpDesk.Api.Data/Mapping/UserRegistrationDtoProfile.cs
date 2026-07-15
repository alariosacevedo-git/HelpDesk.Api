using AutoMapper;
using HelpDesk.Api.Data.Dto;
using HelpDesk.Api.Data.Models;

namespace HelpDesk.Api.Data.Mapping
{
	public class UserRegistrationDtoProfile : Profile
	{
		public UserRegistrationDtoProfile()
		{
			CreateMap<UserRegistrationDto, User>()
				.ForMember(u => u.UserName, opt => opt.MapFrom(x => x.Email))
				.ReverseMap();
		}
	}
}
