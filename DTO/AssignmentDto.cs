using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubFile.DTO
{
    public class AssignmentDto
    {
        public int  Id {get; set;}
        public string CreatedBy {get; set;} = default!;
        public DateTime TimeCreated {get; set;} = DateTime.UtcNow;
        public bool IsDeleted {get; set;} = false;
        public int InstructorId {get; set;}
        public int BatchId {get; set;}
        public string Question{get; set;} = default!;
        public DateTime SubmissionDate {get; set;}
    }

    public class AssignmentRequest
    {
        public int BatchId {get; set;}
        public string Question{get; set;} = default!;
        public DateTime SubmissionDate {get; set;}
    }

    public class AssignmentResponse
    {
        public int Id {get; set;}
        public int BatchId {get; set;}
        public string Question{get; set;} = default!;
        public DateTime SubmissionDate {get; set;}
    }
}
