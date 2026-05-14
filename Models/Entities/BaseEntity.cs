using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubFile.Models.Entities
{
    public abstract class BaseEntity
    {
        public int  Id {get; set;}
        public string CreatedBy {get; set;} = default!;
        public DateTime TimeCreated {get; set;}
        public bool IsDeleted {get; set;}

        public BaseEntity(int id, string createdBy)
        {
            Id = id;
            CreatedBy = createdBy;
            TimeCreated = DateTime.UtcNow;
            IsDeleted = false;
        }
    }
}