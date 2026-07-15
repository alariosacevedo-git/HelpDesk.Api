using HelpDesk.Api.Data.Dto;
using Microsoft.AspNetCore.Identity;

namespace HelpDesk.Api.Data.Repositories
{
	public interface IAccountRepository
	{
		Task<(UserDto, UserRolesDto, SignInResult signInResult)> Login(UserLoginDto userLogin);
		Task<UserRegisteredDto> Register(UserRegistrationDto userRegistration);
	}
}
