using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.Models.Entities;

namespace TechHubFile.Repository.Interfaces
{
    public interface IAssignmentRepository
    {
        void AddToDb(Assignment assignment);
        int GenerateId();
        void ReadAllFromFile();
        void RefreshFile();
        bool CheckAssignment(int batchId);
        Assignment? GetAssignment(int batchId);
        ICollection<Assignment> GetAssignments();

    }
}