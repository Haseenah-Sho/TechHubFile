using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.Models.Entities;

namespace TechHubFile.Repository.Interfaces
{
    public interface IInstructorRepository
    {
        void AddToDb(Instructor instructor);
        int GenerateId();
        void ReadAllFromFile();
        void RefreshFile();
        bool CheckEmail(string email);
        Instructor? GetInstructor(string email);
        ICollection<Instructor>? GetInstructors();
    }
}