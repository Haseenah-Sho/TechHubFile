using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubFile.Models.Entities
{
    public class Instructor : BaseEntity
    {
        public string Name {get; set;} = default!;
        public string Email {get; set;} = default!;
        public string PhoneNo {get; set;} = default!;
        public int LanguageId {get; set;}


        public Instructor (int id, string name, string email, string phoneNo, int languageId, string createdBy) : base(id, createdBy)
        {
            Name = name;
            Email = email;
            PhoneNo = phoneNo;
            LanguageId = languageId;
        }

    }
}