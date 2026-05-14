using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubFile.Models.Entities
{
    public class Submission : BaseEntity
    
    {
        public int StudentId {get; set;}
        public int AssignmentId {get; set;}
        public string Solution {get; set;} = default!;

        public Submission (int id, int studentId, int assignmentId, string solution, string createdBy) : base(id, createdBy)
        {
            StudentId = studentId;
            AssignmentId = assignmentId;
            Solution = solution;
        }
    }
}