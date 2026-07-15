using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Api.Data.Dto
{
    public class UserLoggedInDto
    {     
        public UserDto UserDto { get; set; }
        public UserRolesDto UserRolesDto { get; set; }
        public SignInResult SignInResult { get; set; }
        public string UserJsonToken{ get; set; }
    }
}
