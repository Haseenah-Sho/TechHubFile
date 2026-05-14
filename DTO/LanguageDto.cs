using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubFile.DTO
{
    public class LanguageDto
    {
        public int  Id {get; set;}
        public string CreatedBy {get; set;} = default!;
        public DateTime TimeCreated {get; set;} = DateTime.UtcNow;
        public bool IsDeleted {get; set;} = false;
        public string Name {get; set;} = default!;
    }

    public class LanguageRequest
    {
        public string Name {get; set;} = default!;
    }

    public class LanguageResponse
    {
        public int Id {get; set;}
        public string Name {get; set;} = default!;
    }
}