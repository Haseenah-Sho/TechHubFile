using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubFile.DTO
{
    public class StudentDto
    {
        public int  Id {get; set;}
        public string CreatedBy {get; set;} = default!;
        public DateTime TimeCreated {get; set;} = DateTime.UtcNow;
        public bool IsDeleted {get; set;} = false;
        public string Email {get; set;} = default!;
        public string Password {get; set;} = default!;
        public string Role {get; set;} = default!;
        public string Name {get; set;} = null!;
        public string PhoneNo {get; set;} = null!;
        public int BatchId {get; set;} 
        public string Address {get; set;} = null!;

    }
    public class RegisterStudentRequest
    {
        public string Email {get; set;} = default!;
        public string Password {get; set;} = default!;
        public string Name {get; set;} = default!;
        public string PhoneNo {get; set;} = default!;
        public string Address {get; set;} = default!;
        public int BatchId{get; set;}
    }

    public class RegisterStudentResponse
    {
        public int  Id {get; set;}
        public string Email {get; set;} = default!;
        public string Name {get; set;} = default!;
        public string PhoneNo {get; set;} = default!;
        public int BatchId {get; set;} 
        public string Address {get; set;} = default!;
    }
}