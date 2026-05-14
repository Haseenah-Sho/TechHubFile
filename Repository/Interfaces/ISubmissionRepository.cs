using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.Models.Entities;

namespace TechHubFile.Repository.Interfaces
{
    public interface ISubmissionRepository
    {
        void AddToDb(Submission submission);
        int GenerateId();
        void ReadAllFromFile();
        void RefreshFile();
        bool CheckSubmission(int studentId);
        ICollection<Submission> GetSubmissions();
        Submission? GetSubmission(int assignmentId);

    }
}