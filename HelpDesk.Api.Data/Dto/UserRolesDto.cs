using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Api.Data.Dto
{
    public class UserRolesDto
    {     
        public UserRolesDto()
        {
            Roles = new List<string>();
        }
        public string UserId { get; set; }
        public List<string> Roles { get; set; }
    }
}
