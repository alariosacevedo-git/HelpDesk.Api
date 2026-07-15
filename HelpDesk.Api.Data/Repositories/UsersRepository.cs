using AutoMapper;
using HelpDesk.Api.Data.Dto;
using HelpDesk.Api.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace HelpDesk.Api.Data.Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly ILogger<UsersRepository> _logger;
        private readonly HelpDeskDbContext _helpDeskDbContext;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly PasswordHasher<User> _passwordHasher = new();
        private readonly IMapper _mapper;

        public UsersRepository(ILogger<UsersRepository> logger, HelpDeskDbContext helpDeskDbContext, UserManager<User> userManager, SignInManager<User> signInManager, RoleManager<IdentityRole> roleManager, IMapper mapper) 
        {
            _logger = logger;
            _helpDeskDbContext = helpDeskDbContext;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _mapper = mapper;
        }

        public async Task<UserDto?> GetUserAsync(string userId)
        {
            var user = await _helpDeskDbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return null;
            return _mapper.Map<UserDto>(user);
        }

        public async Task<IEnumerable<UserDto>> GetUsersAsync()
        {
            return await _helpDeskDbContext.Users
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email
                })
                .ToListAsync();
        }

        public async Task<UserDto> CreateUserAsync(UserDto userDto)
        {
            var user = new User
            {
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                Email = userDto.Email,
                UserName = userDto.UserName ?? userDto.Email
            };

            _helpDeskDbContext.Users.Add(user);
            await _helpDeskDbContext.SaveChangesAsync();
            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> UpdateUserAsync(string userId, UserDto userDto)
        {
            var user = await _helpDeskDbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return null;

            user.FirstName = userDto.FirstName;
            user.LastName = userDto.LastName;
            user.Email = userDto.Email;
            await _helpDeskDbContext.SaveChangesAsync();
            return _mapper.Map<UserDto>(user);
        }

        public async Task<bool> DeleteUserAsync(string userId)
        {
            var user = await _helpDeskDbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return false;
            _helpDeskDbContext.Users.Remove(user);
            await _helpDeskDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<(IEnumerable<UserDto>, int totalCount)> SearchUsersAsync(string searchTerm, int pageNumber, int pageSize)
        {
            var query = _helpDeskDbContext.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(u => u.FirstName.Contains(searchTerm) || u.Email.Contains(searchTerm));
            }

            var totalCount = await query.CountAsync();
            var userDtoList = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email
                })
                .ToListAsync();

            return (userDtoList, totalCount);
        }

        public async Task<User?> ValidateCredentialsAsync(string username, string password)
        {
            var user = await _helpDeskDbContext.Users.FirstOrDefaultAsync(u => u.UserName == username);
            if (user == null) return null;

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            return result == PasswordVerificationResult.Success ? user : null;
        }

        public async Task<string?> GetUserRolesAsync(string username)
        {
            var user = await _helpDeskDbContext.Users.FirstOrDefaultAsync(u => u.UserName == username);
            if (user == null) return null;
            var roles = await _userManager.GetRolesAsync(user);
            return roles.FirstOrDefault();
        }
    }
}
