using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubFile.Models.Entities
{
    public class Language : BaseEntity
    {
        public string Name {get; set;} = default!;

        public Language (int id, string name, string createdBy) : base(id, createdBy)
        {
            Name = name;
        }
    }
}