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
    public class UserService : IUserService
    {
        IUserRepository userRepository = new UserRepisitory();

        public LoginResponse? Login(LoginRequest request)
        {
            var user = userRepository.GetUser(request.Email);
            if (user == null)
            {
                return null;
            }
            if (user.Password != request.Password) //BCrypt.Net.BCrypt.Verify(request.Password, userExist.Password
            {
                return null;
            }

            userRepository.AddCurrentUserToDb(request.Email);

            LoginResponse loginResponse = new LoginResponse
            {
                Id = user.Id,
                Email = user.Email,
                Role = user.Role
            };
            return loginResponse;
        }

        public void ReadAllFromFile()
        {
            userRepository.ReadAllFromFile();
        }
    }
}