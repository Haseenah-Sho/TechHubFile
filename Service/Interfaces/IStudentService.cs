using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.DTO;

namespace TechHubFile.Service.Interfaces
{
    public interface IStudentService
    {
        RegisterStudentResponse? Register(RegisterStudentRequest studentRequest);
        void ReadAllFromFile();
    }
}