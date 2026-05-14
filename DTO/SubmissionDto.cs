using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubFile.DTO
{
    public class SubmissionDto
    {
        public int  Id {get; set;}
        public string CreatedBy {get; set;} = default!;
        public DateTime TimeCreated {get; set;} = DateTime.UtcNow;
        public bool IsDeleted {get; set;} = false;
        public int StudentId {get; set;}
        public int AssignmentId {get; set;}
        public string Solution {get; set;} = default!;
    }

    public class SubmissionRequest
    {
        public int StudentId {get; set;}
        public int AssignmentId {get; set;}
        public string Solution {get; set;} = default!;
    }

    public class SubmissionResponse
    {
        public int Id {get; set;}
        public int StudentId {get; set;}
        public int AssignmentId {get; set;}
        public string Solution {get; set;} = default!;
    }
}