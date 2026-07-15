using HelpDesk.Api.Data.Dto;
using HelpDesk.Api.Data.Repositories;
using HelpDesk.Api.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.UI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly ILogger<AccountsController> _logger;
        private readonly IAccountRepository _accountRepository;
        private readonly ITokenService _tokenService;

        public AccountsController(ILogger<AccountsController> logger, IAccountRepository accountRepository, ITokenService tokenService)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
            _tokenService = tokenService ?? throw new ArgumentNullException(nameof(tokenService));
        }

        /// <summary>
        /// User Login - Authentication and Authorization
        /// </summary>
        /// <returns>User's data, User's roles, User's Json Token and SignIn results</returns>
        [HttpPost]
        [AllowAnonymous]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<UserLoggedInDto>> Login([FromBody] UserLoginDto userLoginDto)
        {
            if (userLoginDto == null)
            {
                _logger.LogError("Error: Login attempt with null userLogin object.");
                return BadRequest("Invalid login request.");
            }

            try
            {
                var (userDto, userRolesDto, signInResult) = await _accountRepository.Login(userLoginDto);

                if (userDto == null)
                {
                    return Unauthorized();
                }

                var userLoggedInDto = new UserLoggedInDto
                {
                    UserDto = userDto,
                    UserRolesDto = userRolesDto,
                    SignInResult = signInResult,
                    UserJsonToken = _tokenService.GenerateToken(userDto, userRolesDto ?? new UserRolesDto())
                };

                return Ok(userLoggedInDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred during login.");
            }
        }

        /// <summary>
        /// Account Registration - Create a new user account
        /// </summary>
        /// <returns>Account Data</returns>
        [HttpPost]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<UserRegisteredDto>> Register([FromBody] UserRegistrationDto userRegistrationDto)
        {
            if (userRegistrationDto == null)
            {
                _logger.LogError("Error: account registration with null userRegistrationDto object.");
                return BadRequest("Invalid registration request.");
            }

            try
            {
                var userRegisteredDto = await _accountRepository.Register(userRegistrationDto);

                if (userRegisteredDto == null)
                {
                    return BadRequest("Registration failed.");
                }

                // If repository did not set a token, generate one for the newly created user
                if (userRegisteredDto.Token == null && userRegisteredDto.User != null)
                {
                    userRegisteredDto.Token = _tokenService.GenerateToken(userRegisteredDto.User, new UserRolesDto { UserId = userRegisteredDto.User.Id, Roles = new List<string>() });
                }

                return Ok(userRegisteredDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during account registration");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred during registration.");
            }
        }
    }
}
