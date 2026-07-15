using HelpDesk.Api.Data.Dto;

namespace HelpDesk.Api.UI.Services
{
    public interface ITokenService
    {
        string GenerateToken(UserDto userDto, UserRolesDto userRolesDto);
    }
}
