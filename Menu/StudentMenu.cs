using TechHubFile.DTO;

namespace TechHubFile.Menu
{
    public partial class MainMenu
    {
        public void StudentStart()
        {
            Console.WriteLine(@"...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. View assignment\n2. Submit assignment\n3. Exit");
            string option = Console.ReadLine();
            if (option == "1")
            {
                ViewAssignmentMenu();
                StudentStart();
            }
            else if (option == "2")
            {
                SubmitAssignmentMenu();
                StudentStart();
            }
            else if (option == "3")
            {
                Console.WriteLine("Exiting....");
                Start();
            }
            else
            {
                Console.WriteLine("Incorrect input");
                StudentStart();
            }
        }
        public void ViewAssignmentMenu()
        {
            var response = assignmentService.GetAssignmentsByBatchId();
            if (response.Count == 0)
            {
                Console.WriteLine("Assignment not available for your batch!");
            }
            else
            {
                foreach (var item in response)
                {
                    Console.WriteLine($"{item.Id} : {item.Question}");   
                }
            }
        }
        public void SubmitAssignmentMenu()
        {
            Console.Write("Enter assignment id: ");
            if (!int.TryParse(Console.ReadLine(), out int assignmentId))
            {
                Console.WriteLine("Inalid input! (Assignment ID must be a number)");
                assignmentId = int.Parse(Console.ReadLine());
            }
            Console.Write("Enter assignment solution: ");
            string assignmentSolution = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(assignmentSolution))
            {
                Console.WriteLine("Enter a valid name");
                assignmentSolution = Console.ReadLine();
            }

            SubmissionRequest submissionRequest = new SubmissionRequest()
            {
                AssignmentId = assignmentId,
                Solution = assignmentSolution
            };

            var response = submissionService.CreateSubmission(submissionRequest);
            if (response == null)
            {
                Console.WriteLine("You haven't submitted");
            }
            else
            {
                Console.WriteLine($"{response.StudentId} : {response.AssignmentId} : {response.Solution}");
            }
        }
    }
}