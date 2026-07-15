using HelpDesk.Api.Data.Dto;
using HelpDesk.Api.Data.Models;

namespace HelpDesk.Api.Data.Repositories
{
    public interface IUsersRepository
    {
        Task<UserDto> GetUserAsync(string userId);
        Task<IEnumerable<UserDto>> GetUsersAsync();
        Task<UserDto> CreateUserAsync(UserDto userDto);
        Task<UserDto> UpdateUserAsync(string userId, UserDto userDto);
        Task<bool> DeleteUserAsync(string userId);
        Task<(IEnumerable<UserDto>, int totalCount)> SearchUsersAsync(string searchTerm, int pageNumber, int pageSize);
        Task<User?> ValidateCredentialsAsync(string username, string password);
        Task<string> GetUserRolesAsync(string username);
    }
}
