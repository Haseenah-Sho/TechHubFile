using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubFile.Models.Entities
{
    public class User : BaseEntity
    {
        public string Email {get; set;} = default!;
        public string Password {get; set;} = default!;
        public string Role {get; set;} = default!;

        public User (int id, string email, string password, string role, string createdBy) : base(id, createdBy)
        {
            Email = email;
            Password = password;
            Role = role;
        }
    }
}