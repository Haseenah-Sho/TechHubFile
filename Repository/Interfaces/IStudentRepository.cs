using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.Models.Entities;

namespace TechHubFile.Repository.Interfaces
{
    public interface IStudentRepository
    {
        void AddToDb(Student student);
        int GenerateId();
        Student? GetStudent(string email);
        void ReadAllFromFile();
        void RefreshFile();
        bool IsExist(string email);
    }
}