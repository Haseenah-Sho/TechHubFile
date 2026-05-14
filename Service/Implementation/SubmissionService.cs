using System;
using System.Collections.Generic;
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
    public class SubmissionService : ISubmissionService
    {
        ISubmissionRepository submissionRepository = new SubmissionRepository();
        IUserRepository userRepository = new UserRepisitory();
        IStudentRepository studentRepository = new StudentRepository();
        public SubmissionResponse? CreateSubmission(SubmissionRequest submissionRequest)
        {
            var submissionId = submissionRepository.GenerateId();
            var currentUser = userRepository.GetCurrentUser();
            var student = studentRepository.GetStudent(currentUser);
            
            Submission submission = new Submission(submissionId, student.Id, submissionRequest.AssignmentId, submissionRequest.Solution, currentUser);

            submissionRepository.AddToDb(submission);
            SubmissionResponse submissionResponse = new SubmissionResponse
            {
                Id = submission.Id,
                StudentId = submission.StudentId,
                AssignmentId = submission.AssignmentId,
                Solution = submission.Solution
            };

            return submissionResponse;
        }

        public Submission? GetSubmission(int assignmentId)
        {
            return submissionRepository.GetSubmission(assignmentId);
        }

        public ICollection<Submission> GetSubmissions()
        {
            return submissionRepository.GetSubmissions();
        }

        public ICollection<Submission> GetSubmissions(int assignmentId)
        {
            ICollection<Submission> submissions = new List<Submission>();
            foreach (var item in TechHubContext.submissions)
            {
                if(item.AssignmentId == assignmentId)
                {
                    submissions.Add(item);
                }
            }
            return submissions;
        }

        public void ReadAllFromFile()
        {
            submissionRepository.ReadAllFromFile();
        }
    }
}