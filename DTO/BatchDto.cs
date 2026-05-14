using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubFile.DTO
{
    public class BatchDto
    {
        public int  Id {get; set;}
        public string CreatedBy {get; set;} = default!;
        public DateTime TimeCreated {get; set;} = DateTime.UtcNow;
        public bool IsDeleted {get; set;} = false;
        public string Name {get; set;} = default!;
        public DateTime ResumptionDate {get; set;} = default!;

    }

    public class BatchRequest
    {
        public string Name {get; set;} = default!;
        public DateTime ResumptionDate {get; set;} = default!;
    }

    public class BatchResponse
    {
        public string Name {get; set;} = default!;
        public DateTime ResumptionDate {get; set;} = default!;
    }
}