using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.DTO;

namespace TechHubFile.Menu
{
    public partial class MainMenu
    {
        public void InstructorStart()
        {
            Console.WriteLine("...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. Create assignment\n2. View assignments\n3. View student submission\n4. Go back");
            string option = Console.ReadLine();
            if (option == "1")
            {
                CreateAssignmentMenu();
                InstructorStart();
            }
            else if (option == "2")
            {
                ViewMyAssignments();
                InstructorStart();
            }
            else if (option == "3")
            {
                ViewAllStudentSubmission();
                InstructorStart();
            }
            else if (option == "4")
            {
                Start();
            }
            else
            {
                Console.WriteLine("Invalid option");
                InstructorStart();
            }
        }
        public void CreateAssignmentMenu()
        {
            Console.WriteLine("Select batch:");
            var batches = batchService.GetBatches();
            foreach (var item in batches)
            {
                Console.WriteLine($" {item.Id} {item.Name}");
            }
            int batchId = int.Parse(Console.ReadLine());
            Console.Write("Enter submission date: mm/dd/year: ");
            DateTime submissionDate = DateTime.Parse(Console.ReadLine());
            while(submissionDate <  DateTime.UtcNow)
            {
                Console.Write("Enter a valid date: ");
                submissionDate = DateTime.Parse(Console.ReadLine());
            }
            Console.Write("Enter question: ");
            string assignmentQuestion = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(assignmentQuestion))
            {
                Console.WriteLine("Enter a valid password");
                assignmentQuestion = Console.ReadLine();
            }
            AssignmentRequest assignmentRequest = new AssignmentRequest()
            {
                 BatchId = batchId,
                 Question = assignmentQuestion,
                 SubmissionDate = submissionDate
            };

            var response = assignmentService.CreateAssignment(assignmentRequest);
            if (response == null)
            {
                Console.WriteLine("Assignment already exist");
            }
            else
            {
                Console.WriteLine("Assignment created successfully");
            }
        }
        public void ViewMyAssignments()
        {
            var response = assignmentService.GetAssignmentsByInstyructorId();
            if (response.Count == 0)
            {
                Console.WriteLine("You haven't created any assignments!");
            }
            else
            {
                foreach (var item in response)
                {
                    Console.WriteLine($"{item.Id} : {item.Question}");   
                }
            }
        }
        public void ViewAllStudentSubmission()
        {
            Console.WriteLine("Enter assignment id: ");
            int assignmentId = int.Parse(Console.ReadLine());
            var submission = submissionService.GetSubmissions(assignmentId);
            if (submission.Count == 0)
            {
                Console.WriteLine("Submissions not available");
            }
            else
            {
                foreach (var item in submission)
                {
                    Console.WriteLine($"{item.AssignmentId}\n{item.StudentId}\n{item.Solution}");
                }
            }
        }
    }
}