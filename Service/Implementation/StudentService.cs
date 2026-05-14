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
    public class StudentService : IStudentService
    {
        IStudentRepository studentRepository = new StudentRepository();
        IUserRepository userRepository = new UserRepisitory();

        public void ReadAllFromFile()
        {
            studentRepository.ReadAllFromFile();
        }

        public RegisterStudentResponse? Register(RegisterStudentRequest studentRequest)
        {
            var emailExist = userRepository.IsExist(studentRequest.Email);
            if (emailExist)
            {
                return null;
            }
            var userId = userRepository.GenerateId();
            User user = new User(userId, studentRequest.Email, studentRequest.Password, "app_Student", studentRequest.Email);
            var studentId = studentRepository.GenerateId();
            Student student = new Student(studentId, studentRequest.Name, studentRequest.Email, studentRequest.PhoneNo, studentRequest.Address,studentRequest.BatchId, studentRequest.Email);

            userRepository.AddToDb(user);
            studentRepository.AddToDb(student);

            RegisterStudentResponse studentResponse = new RegisterStudentResponse
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                PhoneNo = student.PhoneNo,
                Address = student.Address
            };
            return studentResponse;
        }
    }
}