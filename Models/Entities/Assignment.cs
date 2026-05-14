using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubFile.Models.Entities
{
    public class Assignment : BaseEntity
    {
        public int InstructorId {get; set;}
        public int BatchId {get; set;}
        public string Question{get; set;} = default!;
        public DateTime SubmissionDate {get; set;}

        public Assignment (int id, int instructorId, int batchId, string question, DateTime submissionDate, string createdBy) : base(id, createdBy)
        {
            InstructorId = instructorId;
            BatchId = batchId;
            SubmissionDate = submissionDate;
            Question = question;
        }
    }
}