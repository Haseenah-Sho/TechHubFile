using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using TechHubFile.Context;
using TechHubFile.Models.Entities;
using TechHubFile.Repository.Interfaces;

namespace TechHubFile.Repository.Implementation
{
    public class StudentRepository : IStudentRepository
    {
        public void AddToDb(Student student)
        {
            TechHubContext.students.Add(student);
            using (StreamWriter streamWriter = new StreamWriter(TechHubContext.studentFile))
            {
                streamWriter.WriteLine(JsonSerializer.Serialize(student));
            }
        }

        public int GenerateId()
        {
            return TechHubContext.students.Count + 1;
        }

        public Student? GetStudent(string email)
        {
            foreach (var student in TechHubContext.students)
            {
                if (student.Email == email)
                {
                    return student;
                }
            }
            return null;
        }

        public bool IsExist(string email)
        {
            foreach (var student in TechHubContext.students)
            {
                if (student.Email == email)
                {
                    return true;
                }
            }
            return false;
        }

        public void ReadAllFromFile()
        {
            var students = File.ReadAllLines(TechHubContext.studentFile);
            foreach (var student in students)
            {
                TechHubContext.students.Add(JsonSerializer.Deserialize<Student>(student));
            }
        }

        public void RefreshFile()
        {
            using (StreamWriter streamWriter = new StreamWriter(TechHubContext.studentFile, false))
            {
                foreach (var student in TechHubContext.students)
                {
                    streamWriter.WriteLine(JsonSerializer.Serialize(student));
                }
            }
        }
    }
}