using AutoMapper;
using HelpDesk.Api.Data.Dto;
using HelpDesk.Api.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace HelpDesk.Api.Data.Repositories
{
	public class AccountRepository : IAccountRepository
	{
		private readonly ILogger<AccountRepository> _logger;
		private readonly UserManager<User> _userManager;
		private readonly SignInManager<User> _signInManager;
		private readonly IMapper _mapper;

		public AccountRepository(ILogger<AccountRepository> logger, UserManager<User> userManager, SignInManager<User> signInManager, IMapper mapper)
		{
			ArgumentNullException.ThrowIfNull(logger);
			ArgumentNullException.ThrowIfNull(userManager);
			ArgumentNullException.ThrowIfNull(signInManager);
			ArgumentNullException.ThrowIfNull(mapper);

			_logger = logger;
			_userManager = userManager;
			_signInManager = signInManager;
			_mapper = mapper;
		}

		public async Task<(UserDto, UserRolesDto, SignInResult signInResult)> Login(UserLoginDto userLogin)
		{
			if (userLogin is null)
				throw new ArgumentNullException(nameof(userLogin));

			// Attempt sign-in
			var signInResult = await _signInManager.PasswordSignInAsync(userLogin.Email, userLogin.Password, userLogin.RememberMe, lockoutOnFailure: false);

			var userDto = new UserDto();
			var userRolesDto = new UserRolesDto();

			if (signInResult.Succeeded)
			{
				var user = await _userManager.FindByEmailAsync(userLogin.Email);
				if (user != null)
				{
					userDto = _mapper.Map<UserDto>(user);
					userRolesDto.UserId = userDto.Id;
					var roles = await _userManager.GetRolesAsync(user);
					if (roles != null && roles.Any())
						userRolesDto.Roles.AddRange(roles);
				}
				else
				{
					_logger.LogWarning("SignIn succeeded but user not found for email {Email}", userLogin.Email);
				}
			}

			return (userDto, userRolesDto, signInResult);
		}

		public async Task<UserRegisteredDto> Register(UserRegistrationDto userRegistration)
		{
			if (userRegistration is null)
				throw new ArgumentNullException(nameof(userRegistration));

			var userRegisteredDto = new UserRegisteredDto();

			var user = _mapper.Map<User>(userRegistration);

			try
			{
				var identityResult = await _userManager.CreateAsync(user, userRegistration.Password);
				userRegisteredDto.IdentityResult = identityResult;

				if (identityResult.Succeeded)
				{
					// assign default role
					await _userManager.AddToRoleAsync(user, "Visitor");
					userRegisteredDto.User = _mapper.Map<UserDto>(user);
				}
				else
				{
					_logger.LogWarning("User registration failed: {Errors}", string.Join(';', identityResult.Errors.Select(e => e.Description)));
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Unexpected error while registering user {Email}", userRegistration.Email);
				throw;
			}

			return userRegisteredDto;
		}

	}
}
