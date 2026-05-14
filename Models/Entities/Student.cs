using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubFile.Models.Entities
{
    public class Student : BaseEntity
    {
        public string Name {get; set;} = default!;
        public string Email {get; set;} = default!;
        public string PhoneNo {get; set;} = default!;
        public string Address {get; set;} = default!;
        public int BatchId{get; set;}


        public Student (int id, string name, string email, string phoneNo, string address,int batchId, string createdBy) : base(id, createdBy)
        {
            Name = name;
            Email = email;
            PhoneNo = phoneNo;
            Address = address;
            BatchId = batchId;
        }

    }
}