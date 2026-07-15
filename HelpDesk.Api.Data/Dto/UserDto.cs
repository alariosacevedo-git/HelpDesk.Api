using Microsoft.AspNetCore.Identity;

namespace HelpDesk.Api.Data.Dto
{
    public class UserDto : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}
