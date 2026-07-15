using HelpDesk.Api.Data.Dto;
using HelpDesk.Api.Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.UI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly ILogger<UsersController> _logger;
        private readonly IUsersRepository _usersRepository;

        public UsersController(ILogger<UsersController> logger, IUsersRepository usersRepository)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _usersRepository = usersRepository ?? throw new ArgumentNullException(nameof(usersRepository));
        }

        /// <summary>
        /// Get a list of entities: UserDto
        /// </summary>
        /// <returns>List of UserDto</returns>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<UserDto>>> List()
        {
            try
            {
                var usersDtoList = await _usersRepository.GetUsersAsync();
                return Ok(usersDtoList);
            }
            catch (Exception ex)
            {
                return HandleException(ex, "An error occurred while retrieving users.");
            }
        }

        /// <summary>
        /// Create a new entity: UserDto
        /// </summary>
        /// <returns>UserDto</returns>
        [HttpPost]
        [AllowAnonymous]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UserDto>> Create([FromBody] UserDto userDto)
        {
            if (userDto == null)
                return BadRequest("User data is required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var created = await _usersRepository.CreateUserAsync(userDto);
                if (created == null)
                    return StatusCode(StatusCodes.Status500InternalServerError, "Failed to create user.");

                return CreatedAtAction(nameof(GetUser), new { userId = created.Id }, created);
            }
            catch (Exception ex)
            {
                return HandleException(ex, "An error occurred while creating user.");
            }
        }

        /// <summary>
        /// Gets a single entity by identifier: UserDto
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>UserDto</returns>
        [HttpGet("{userId}")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UserDto>> GetUser(string userId)
        {
            try
            {
                var userDto = await _usersRepository.GetUserAsync(userId);
                if (userDto == null)
                    return NotFound();

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                return HandleException(ex, "An error occurred while retrieving the user.", userId);
            }
        }

        /// <summary>
        /// Update the entity: UserDto
        /// </summary>
        /// <param name="userId">userId</param>
        /// <returns>UserDto</returns>
        [HttpPut("{userId}")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UserDto>> UpdateUser(string userId, [FromBody] UserDto userDto)
        {
            if (userDto == null)
                return BadRequest("User data is required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (userId != userDto.Id)
                return BadRequest("User ID mismatch.");

            try
            {
                var updatedUserDto = await _usersRepository.UpdateUserAsync(userId, userDto);
                if (updatedUserDto == null)
                    return NotFound();

                return Ok(updatedUserDto);
            }
            catch (Exception ex)
            {
                return HandleException(ex, "An error occurred while updating the user.", userId);
            }
        }

        /// <summary>
        /// Delete the entity: UserDto
        /// </summary>
        /// <param name="userId">userId</param>
        /// <returns>Bool</returns>
        [HttpDelete("{userId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            try
            {
                var deleted = await _usersRepository.DeleteUserAsync(userId);
                if (!deleted)
                    return NotFound();

                return NoContent();
            }
            catch (Exception ex)
            {
                return HandleException(ex, "An error occurred while deleting the user.", userId);
            }
        }

        /// <summary>
        /// Find entities by filter conditions: UserDto
        /// </summary>
        /// <returns>List of UserDto</returns>
        [HttpGet("search")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> SearchUsers([FromQuery] string searchTerm, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var (users, totalCount) = await _usersRepository.SearchUsersAsync(searchTerm, pageNumber, pageSize);
                return Ok(new { users, totalCount });
            }
            catch (Exception ex)
            {
                return HandleException(ex, "An error occurred while searching for users.", searchTerm);
            }
        }

        private ActionResult HandleException(Exception ex, string publicMessage, params object[] args)
        {
            if (args != null && args.Length > 0)
                _logger.LogError(ex, publicMessage + " Args: {Args}", args);
            else
                _logger.LogError(ex, publicMessage);

            return StatusCode(StatusCodes.Status500InternalServerError, publicMessage);
        }
    }
}
