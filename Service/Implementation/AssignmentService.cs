using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.Context;
using TechHubFile.DTO;
using TechHubFile.Models.Entities;
using TechHubFile.Repository.Implementation;
using TechHubFile.Repository.Interfaces;
using TechHubFile.Service.Interfaces;

namespace TechHubFile.Service.Implementation
{
    public class AssignmentService : IAssignmentService
    {
        IAssignmentRepository assignmentRepository = new AssignmentRepository();
        IInstructorRepository instructorRepository = new InstructorRepository();
        IUserRepository userRepository = new UserRepisitory();
        IStudentRepository studentRepository = new StudentRepository();
        public AssignmentResponse? CreateAssignment(AssignmentRequest assignmentRequest)
        {
            
            var assignmentExist = assignmentRepository.CheckAssignment(assignmentRequest.BatchId);
            if (assignmentExist)
            {
                return null;
            }
            var assignmentId = assignmentRepository.GenerateId();
            var email = userRepository.GetCurrentUser();
            var instructor = instructorRepository.GetInstructor(email);
            Assignment assignment = new Assignment(assignmentId, instructor.Id, assignmentRequest.BatchId, assignmentRequest.Question, assignmentRequest.SubmissionDate, userRepository.GetCurrentUser());

            assignmentRepository.AddToDb(assignment);
            AssignmentResponse assignmentResponse = new AssignmentResponse()
            {
                Id = assignment.Id,
                BatchId = assignment.BatchId,
                Question = assignment.Question,
                SubmissionDate = assignment.SubmissionDate   
            };
            return assignmentResponse;
        }

        public Assignment? GetAssignment(int batchId)
        {
            return assignmentRepository.GetAssignment(batchId);
        }

        public ICollection<Assignment> GetAssignments()
        {
            return assignmentRepository.GetAssignments();
        }

        public ICollection<Assignment> GetAssignmentsByBatchId()
        {
            var email = userRepository.GetCurrentUser();
            var student = studentRepository.GetStudent(email);
            ICollection<Assignment> assignments = new List<Assignment>();
            foreach (var item in TechHubContext.assignments)
            {
                if(item.BatchId == student.BatchId)
                {
                    assignments.Add(item);
                }
            }
            return assignments;
        }

        public ICollection<Assignment> GetAssignmentsByInstyructorId()
        {
            var email = userRepository.GetCurrentUser();
            var instructor = instructorRepository.GetInstructor(email);
            ICollection<Assignment> assignments = new List<Assignment>();
            foreach (var item in TechHubContext.assignments)
            {
                if(item.InstructorId == instructor.Id)
                {
                    assignments.Add(item);
                }
            }
            return assignments;
        }

        public void ReadAllFromFile()
        {
            assignmentRepository.ReadAllFromFile();
        }
    }
}