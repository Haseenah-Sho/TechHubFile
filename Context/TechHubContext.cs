using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.Models.Entities;

namespace TechHubFile.Context
{
    public class TechHubContext
    {
        public static ICollection<User> users = [
            new User(1, "admin@gmail.com", "1234", "app_MD","admin@gmail.com"),
            new (2, "ade@gmail.com", "2345", "app_Instructor", "admin@gmail.com"),
            new (3, "ola@gmail.com", "3456", "app_Student", "ola@gmail.com")]; 

        public static ICollection<Assignment> assignments = [];
        public static ICollection<Batch> batches = [
            new (1, "batch 1", DateTime.Parse("12/3/2025"), "admin@gmail.com"),
            new (2, "batch 2", DateTime.Parse("01/1/2026"), "admin@gmail.com")];
        public static ICollection<Instructor> instructors = [new Instructor (1, "ade", "ade@gmail.com", "08112250621", 1, "admin@gmail.com")];
        public static ICollection<Language> languages = [new Language (1, "C#", "admin@gmail.com"), new (2, "Python", "admin@gmail.com")];
        public static ICollection<Student> students = [new Student (1, "ola", "ola@gmail.com", "08161524345", "abk", 1, "ola@gmail.com")];
        public static ICollection<Submission> submissions = [];

        public const string assignmentFile = @"C:\Users\user\OneDrive\Desktop\TechHubFile\Files\Assignment.txt";
        public const string batchFile = @"C:\Users\user\OneDrive\Desktop\TechHubFile\Files\Batch.txt";
        public const string instructorFile = @"C:\Users\user\OneDrive\Desktop\TechHubFile\Files\Instructor.txt";
        public const string languageFile = @"C:\Users\user\OneDrive\Desktop\TechHubFile\Files\Language.txt";
        public const string studentFile = @"C:\Users\user\OneDrive\Desktop\TechHubFile\Files\Student.txt";
        public const string submissionFile = @"C:\Users\user\OneDrive\Desktop\TechHubFile\Files\Submission.txt";
        public const string userFile = @"C:\Users\user\OneDrive\Desktop\TechHubFile\Files\User.txt";

        public static string CurrentLoggedInEmail = "";

    }
}