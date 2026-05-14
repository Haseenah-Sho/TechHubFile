using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubFile.Models.Entities
{
    public class Batch : BaseEntity
    {
        public string Name {get; set;} = default!;
        public DateTime ResumptionDate {get; set;} = default!;

        public Batch (int id, string name, DateTime resumptionDate, string createdBy) : base(id, createdBy)
        {
            Name = name;
            ResumptionDate = resumptionDate;
        }
    }
}