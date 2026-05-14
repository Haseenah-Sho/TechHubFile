using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using TechHubFile.Context;
using TechHubFile.Models.Entities;
using TechHubFile.Repository.Interfaces;

namespace TechHubFile.Repository.Implementation
{
    public class InstructorRepository : IInstructorRepository
    {
        public void AddToDb(Instructor instructor)
        {
            TechHubContext.instructors.Add(instructor);
            using (StreamWriter streamWriter = new StreamWriter(TechHubContext.instructorFile, true))
            {
                streamWriter.WriteLine(JsonSerializer.Serialize(instructor));
            }
        }

        public bool CheckEmail(string email)
        {
            foreach (var instructor in TechHubContext.instructors)
            {
                if (instructor.Email == email)
                {
                    return true;
                }
            }
            return false;
        }

        public int GenerateId()
        {
            return TechHubContext.instructors.Count + 1;
        }

        public Instructor? GetInstructor(string email)
        {
            foreach (var instructor in TechHubContext.instructors)
            {
                if (instructor.Email == email)
                {
                    return instructor;
                }
            }
            return null;
        }

        public ICollection<Instructor>? GetInstructors()
        {
            //ICollection<Instructor> instructors = new List<Instructor>();
            return TechHubContext.instructors;
        }

        public void ReadAllFromFile()
        {
            var instructors = File.ReadAllLines(TechHubContext.instructorFile);
            foreach (var instructor in instructors)
            {
                TechHubContext.instructors.Add(JsonSerializer.Deserialize<Instructor>(instructor));
            }
        }

        public void RefreshFile()
        {
            using (StreamWriter streamWriter = new StreamWriter(TechHubContext.instructorFile, false))
            {
                foreach (var instructor in TechHubContext.instructors)
                {
                    streamWriter.WriteLine(JsonSerializer.Serialize(instructor));
                }
            }
        }
    }
}