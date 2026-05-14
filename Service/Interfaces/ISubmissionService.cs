using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.DTO;
using TechHubFile.Models.Entities;

namespace TechHubFile.Service.Interfaces
{
    public interface ISubmissionService
    {
        SubmissionResponse? CreateSubmission(SubmissionRequest submissionRequest);
        Submission? GetSubmission(int batchId);
        ICollection<Submission> GetSubmissions();
        void ReadAllFromFile();
        ICollection<Submission> GetSubmissions(int assignmentId);
    }
}