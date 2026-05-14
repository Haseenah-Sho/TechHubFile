using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.DTO;
using TechHubFile.Models.Entities;
using TechHubFile.Service.Implementation;
using TechHubFile.Service.Interfaces;

namespace TechHubFile.Menu
{
    public partial class MainMenu
    {
        IAssignmentService assignmentService = new AssignmentService();
        IBatchService batchService = new BatchService();
        IInstructorService instructorService = new InstructorService();
        ILanguageService languageService = new LanguageService();
        IStudentService studentService = new StudentService();
        ISubmissionService submissionService = new SubmissionService();
        IUserService userService = new UserService();

        public void ReadAllFromFile()
        {
            assignmentService.ReadAllFromFile();
            batchService.ReadAllFromFile();
            instructorService.ReadAllFromFile();
            languageService.ReadAllFromFile();
            studentService.ReadAllFromFile();
            submissionService.ReadAllFromFile();
            userService.ReadAllFromFile();

        }
        public void Start()
        {
            Console.WriteLine("Welcome to code learners hub");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("Select: \n 1. To Register\n 2. To Login\n 3. Quit");
            string option = Console.ReadLine();
            if (option == "1")
            {
                RegisterMenu();
                Start();
            }
            else if (option == "2")
            {
                Login();
            }
            else if (option == "3")
            {
                Console.WriteLine("thanks");
            }
            else
            {
                Console.WriteLine("Invalid input");
                Start();
            }
        }

        public void Login()
        {
            Console.WriteLine("Welcome to code learners hub");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.Write("Enter email: ");
            string email = Console.ReadLine();

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            LoginRequest loginRequest = new LoginRequest()
            {
                Email = email,
                Password = password
            };
            var response = userService.Login(loginRequest);
            if (response == null)
            {
                Console.WriteLine("Invalid credentials");
                Start();
            }
            else
            {
                Console.WriteLine("Login successful");
                if (response.Role == "app_MD")
                {
                    MdStart();
                }
                if (response.Role == "app_Student")
                {
                    StudentStart();
                }
                if (response.Role == "app_Instructor")
                {
                    InstructorStart();
                }
            }
        }

        public void RegisterMenu()
        {
            Console.Write("Enter name: ");
            string name = Console.ReadLine();
            while(string.IsNullOrWhiteSpace(name))
            {
                Console.Write("Enter a valid name: ");
                name = Console.ReadLine();
            }
            Console.Write("Enter phone number: ");
            string phoneNo = Console.ReadLine();
            while(string.IsNullOrWhiteSpace(name) || phoneNo.Length != 11)
            {
                Console.WriteLine("Invalid phone number! (phone number must be up to 11 digits)");
                Console.Write("Enter phone number: ");
                phoneNo = Console.ReadLine();
            }
            Console.Write("Enter address: ");
            string address = Console.ReadLine();
            Console.Write("Enter email: ");
            string email = Console.ReadLine();
            while (!email.Contains("@") || email.Substring(email.Length-4, 4) != ".com")
            {
                Console.WriteLine("invalid email");
                Console.Write("Enter a valid email: ");
                email = Console.ReadLine();
            }
            Console.Write("Enter password: ");
            string password = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(password) || password.Length < 4)
            {
                Console.Write("Enter a valid password: ");
                password = Console.ReadLine();
            }
            var batches = batchService.GetBatches();
            Console.WriteLine("Select batch");
            foreach (var item in batches)
            {
                Console.WriteLine($" {item.Id} : {item.Name}");
            }
            int batchId = int.Parse(Console.ReadLine());
            RegisterStudentRequest studentRequest = new RegisterStudentRequest()
            {
                Name = name,
                PhoneNo = phoneNo,
                Address = address,
                Email = email,
                Password = password,
                BatchId = batchId
            };
            var response = studentService.Register(studentRequest);
            if (response == null)
            {
                Console.WriteLine("Already exists");
            }
            else
            {
                Console.WriteLine("Registration successful!");
            }
        }
    }
}