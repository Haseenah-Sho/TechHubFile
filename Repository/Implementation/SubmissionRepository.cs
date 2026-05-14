using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using TechHubFile.Context;
using TechHubFile.Models.Entities;
using TechHubFile.Repository.Interfaces;

namespace TechHubFile.Repository.Implementation
{
    public class SubmissionRepository : ISubmissionRepository
    {
        public void AddToDb(Submission submission)
        {
            TechHubContext.submissions.Add(submission);
            using (StreamWriter streamWriter = new StreamWriter(TechHubContext.submissionFile, true))
            {
                streamWriter.WriteLine(JsonSerializer.Serialize(submission));
            }
        }

        public bool CheckSubmission(int studentId)
        {
            foreach (var submission in TechHubContext.submissions)
            {
                if (submission.StudentId == studentId)
                {
                    return true;
                }
            }
            return false;
        }

        public int GenerateId()
        {
            return TechHubContext.submissions.Count + 1;
        }

        public Submission? GetSubmission(int assignmentId)
        {
            foreach (var submission in TechHubContext.submissions)
            {
                if (submission.AssignmentId == assignmentId)
                {
                    return submission;
                }
            }
            return null;
        }

        public ICollection<Submission> GetSubmissions()
        {
            return TechHubContext.submissions;
        }

        public void ReadAllFromFile()
        {
            var submissions = File.ReadAllLines(TechHubContext.submissionFile);
            foreach (var submission in submissions)
            {
                TechHubContext.submissions.Add(JsonSerializer.Deserialize<Submission>(submission));
            }
        }

        public void RefreshFile()
        {
            using (StreamWriter streamWriter = new StreamWriter(TechHubContext.submissionFile, false))
            foreach (var submission in TechHubContext.submissions)
            {
                streamWriter.WriteLine(JsonSerializer.Serialize(submission));
            }
        }
    }
}