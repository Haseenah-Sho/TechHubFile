using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.DTO;
using TechHubFile.Models.Entities;
using TechHubFile.Repository.Implementation;
using TechHubFile.Repository.Interfaces;
using TechHubFile.Service.Interfaces;

namespace TechHubFile.Service.Implementation
{
    public class InstructorService : IInstructorService
    {
        IInstructorRepository instructorRepository = new InstructorRepository();
        ILanguageRepository languageRepository = new LanguageRepository();
        IUserRepository userRepository = new UserRepisitory();

        public Instructor? GetInstructor(string email)
        {
            return instructorRepository.GetInstructor(email);
        }

        public ICollection<Instructor> GetInstructors()
        {
            return instructorRepository.GetInstructors();
        }

        public void ReadAllFromFile()
        {
            instructorRepository.ReadAllFromFile();
        }

        public InstructorResponse? Register(InstructorRequest instructorRequest)
        {
            var emailExist = userRepository.IsExist(instructorRequest.Email);
            if (emailExist)
            {
                return null;
            }

            var instructorId = instructorRepository.GenerateId();
            var languageId = languageRepository.GenerateId();
            Instructor instructor = new Instructor(instructorId, instructorRequest.Name, instructorRequest.Email, instructorRequest.PhoneNo, languageId, instructorRequest.Email);
            var userId = userRepository.GenerateId();
            User user = new User(userId, instructorRequest.Email, instructorRequest.Password, "app_Instructor", instructorRequest.Email);

            userRepository.AddToDb(user);
            instructorRepository.AddToDb(instructor);

            InstructorResponse instructorResponse = new InstructorResponse
            {
                Id = instructor.Id,
                Name = instructor.Name,
                Email = instructor.Email,
                PhoneNo = instructor.PhoneNo,
                LanguageId = instructor.LanguageId
            };

            return instructorResponse;
        } 
    }
}