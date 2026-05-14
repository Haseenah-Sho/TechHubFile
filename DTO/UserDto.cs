using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubFile.DTO
{
    public class UserDto
    {
        public int  Id {get; set;}
        public string CreatedBy {get; set;} = default!;
        public DateTime TimeCreated {get; set;} = DateTime.UtcNow;
        public bool IsDeleted {get; set;} = false;
        public string Email {get; set;} = default!;
        public string Password {get; set;} = default!;
        public string Role {get; set;} = default!;
    }

    public class LoginRequest
    {
        public string Email {get; set;} = default!;
        public string Password {get; set;} = default!;
    }

    public class LoginResponse
    {
        public int  Id {get; set;}
        public string Email {get; set;} = default!;
        public string Role {get; set;} = default!;
    }
}