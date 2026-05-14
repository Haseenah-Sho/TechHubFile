using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.DTO;
using TechHubFile.Models.Entities;

namespace TechHubFile.Service.Interfaces
{
    public interface IInstructorService
    {
        InstructorResponse? Register(InstructorRequest instructorRequest);
        Instructor? GetInstructor(string email);
        ICollection<Instructor> GetInstructors();
        void ReadAllFromFile();
        
    }
}