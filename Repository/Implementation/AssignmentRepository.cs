using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using TechHubFile.Context;
using TechHubFile.Models.Entities;
using TechHubFile.Repository.Interfaces;

namespace TechHubFile.Repository.Implementation
{
    public class AssignmentRepository : IAssignmentRepository
    {

        public void AddToDb(Assignment assignment)
        {
            TechHubContext.assignments.Add(assignment);
            using (StreamWriter streamWriter = new StreamWriter(TechHubContext.assignmentFile, true))
            {
                streamWriter.WriteLine(JsonSerializer.Serialize(assignment));
            }
        }

        public bool CheckAssignment(int batchId)
        {
            foreach (var assignment in TechHubContext.assignments)
            {
                if (assignment.BatchId == batchId)
                {
                    return true;
                }
            }
            return false;
        }

        public int GenerateId()
        {
            return TechHubContext.assignments.Count + 1;
        }

        public Assignment? GetAssignment(int batchId)
        {
            foreach (var assignment in TechHubContext.assignments)
            {
                if (assignment.BatchId == batchId)
                {
                    return assignment;
                }
            }
            return null;
        }

        public ICollection<Assignment> GetAssignments()
        {
            return TechHubContext.assignments;
            // ICollection<Assignment> assignments = new List<Assignment>();
            // foreach (var item in TechHubContext.assignments)
            // {
            //     if (item.BatchId == batchId)
            //     {
            //         assignments.Add(item);
            //     }
            // }
            // return assignments;
        } 

        public void ReadAllFromFile()
        {
            var assignments = File.ReadAllLines(TechHubContext.assignmentFile);
            foreach (var assignment in assignments)
            {
                TechHubContext.assignments.Add(JsonSerializer.Deserialize<Assignment>(assignment));
            }
        }

        public void RefreshFile()
        {
            using (StreamWriter streamWriter = new StreamWriter(TechHubContext.assignmentFile, false))
            {
                foreach (var assignment in TechHubContext.assignments)
                {
                    streamWriter.WriteLine(JsonSerializer.Serialize(assignment));
                }
            }
        }
    }
}