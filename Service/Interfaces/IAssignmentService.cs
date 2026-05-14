using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.DTO;
using TechHubFile.Models.Entities;

namespace TechHubFile.Service.Interfaces
{
    public interface IAssignmentService
    {
        AssignmentResponse? CreateAssignment(AssignmentRequest assignmentRequest);
        ICollection<Assignment> GetAssignments();
        Assignment? GetAssignment(int batchId);
        void ReadAllFromFile();
        ICollection<Assignment> GetAssignmentsByBatchId();
        ICollection<Assignment> GetAssignmentsByInstyructorId();
    }
}