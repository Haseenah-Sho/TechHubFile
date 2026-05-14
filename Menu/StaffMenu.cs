using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.DTO;
using TechHubFile.Service.Implementation;
using TechHubFile.Service.Interfaces;

namespace TechHubFile.Menu
{
    public partial class MainMenu
    {
        public void StaffMgtMenu()
        {
            Console.WriteLine(@"...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. Register instructor\n2. View instructor details\n3. View all instructors\n4. Go Back\n5. Logout");
            string option = Console.ReadLine();
            if (option == "1")
            {
                RegisterInstructor();
                StaffMgtMenu();

            }
            else if (option == "2")
            {
                ViewInstructorDetails();
                StaffMgtMenu();

            }
            else if (option == "3")
            {
                ViewAllInstructors();
                StaffMgtMenu();

            }
            else if (option == "4")
            {
                MdStart();
            }
            else if (option == "5")
            {
                Start();
            }
            else
            {
                Console.WriteLine("Invalid input");
                Start();
            }
        }

        public void RegisterInstructor()
        {
            Console.Write("Enter Email: ");
            string email = Console.ReadLine();
            while (!email.Contains("@") || email.Substring(email.Length-4, 4) != ".com")
            {
                Console.WriteLine("invalid email");
                Console.Write("Enter a valid email: ");
                email = Console.ReadLine();
            }
            Console.Write("Enter Password: ");
            string password = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Enter a valid password");
                password = Console.ReadLine();
            }
            else if (password.Length < 4)
            {
                Console.WriteLine("enter at least 4 characters");
                password = Console.ReadLine();
            }
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Enter a valid name");
                name = Console.ReadLine();
            }
            Console.Write("Enter Phone Number: ");
            string phoneNo = Console.ReadLine();
            if (phoneNo.Length != 11)
            {
                Console.WriteLine("Invalid phone number! (phone number must be up to 11 digits)");
                Console.WriteLine("Enter phone number");
                phoneNo = Console.ReadLine();
            }
            var languages = languageService.GetLanguages();
            if(languages.Count == 0)
            {
                Console.WriteLine("No stack registered yet");
                StaffMgtMenu();
            }
            Console.WriteLine("Select Stack: ");
            foreach (var item in languages)
            {
                Console.WriteLine($" {item.Id} {item.Name}");   
            }

            int langId = int.Parse(Console.ReadLine());

            InstructorRequest instructorRequest = new InstructorRequest()
            {
                Email = email,
                Password = password,
                Name = name,
                PhoneNo = phoneNo,
                LanguageId = langId
            };
            var response = instructorService.Register(instructorRequest);
            if (response == null)
            {
                Console.WriteLine("Registration failed");
            }
            else
            {
                Console.WriteLine("Instructor successfully registered");
            }
        }
        public void ViewInstructorDetails()
        {
            Console.Write("Enter email: ");
            string email = Console.ReadLine();
            InstructorResponse instructorResponse = new InstructorResponse()
            {
                Email = email,
            };
            var response = instructorService.GetInstructor(email);
            if (response == null)
            {
                Console.WriteLine("Instructor not found");
            }
            else
            {
                Console.WriteLine($"Instructor's detail: \nName: {response.Name}\nEmail: {response.Email}\nPhone number: {response.PhoneNo}");

            }
        }
        public void ViewAllInstructors()
        {
            var instructor = instructorService.GetInstructors();
            if (instructor.Count == 0)
            {
                Console.WriteLine("Instructors not found.");
            }
            else
            {
                foreach (var item in instructor)
                {
                    Console.WriteLine($"{item.Id}\t{item.Name}\t{item.Email}\t{item.PhoneNo}");
                }
            }
        }


    
    }
}