using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubFile.DTO
{
    public class InstructorDto
    {
        public int  Id {get; set;}
        public string CreatedBy {get; set;} = default!;
        public DateTime TimeCreated {get; set;} = DateTime.UtcNow;
        public bool IsDeleted {get; set;} = false;
        public string Name {get; set;} = default!;
        public string Email {get; set;} = default!;
        public string PhoneNo {get; set;} = default!;
        public int LanguageId {get; set;}
    }

    public class InstructorRequest
    {
        public string Name {get; set;} = default!;
        public string Email {get; set;} = default!;
        public string Password {get; set;} = default!;
        public string PhoneNo {get; set;} = default!;
        public int LanguageId {get; set;}
    }

    public class InstructorResponse
    {
        public int Id {get; set;}
        public string Name {get; set;} = default!;
        public string Email {get; set;} = default!;
        public string PhoneNo {get; set;} = default!;
        public int LanguageId {get; set;} 
    }
}