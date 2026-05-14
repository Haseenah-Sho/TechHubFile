using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.DTO;
using TechHubFile.Models.Entities;

namespace TechHubFile.Service.Interfaces
{
    public interface IUserService
    {
        LoginResponse? Login(LoginRequest request);
        void ReadAllFromFile();
    }
}