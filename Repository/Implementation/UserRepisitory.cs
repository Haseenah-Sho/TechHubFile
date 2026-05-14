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
    public class UserRepisitory : IUserRepository
    {

        public void AddCurrentUserToDb(string email)
        {
            TechHubContext.CurrentLoggedInEmail = email;
        }

        public void AddToDb(User user)
        {
            TechHubContext.users.Add(user);
            using (StreamWriter streamWriter = new StreamWriter(TechHubContext.userFile, true))
            {
                streamWriter.WriteLine(JsonSerializer.Serialize(user));
            }
        }

        public int GenerateId()
        {
            return TechHubContext.users.Count + 1;
        }

        public string GetCurrentUser()
        {
            return TechHubContext.CurrentLoggedInEmail;
        }

        public User? GetUser(string email)
        {
            foreach (var user in TechHubContext.users)
            {
                if (user.Email == email)
                {
                    return user;
                }
            }
            return null;
        }

        public bool IsExist(string email)
        {
            foreach (var user in TechHubContext.users)
            {
                if (user.Email == email)
                {
                    return true;
                }
            }
            return false;
        }

        public void ReadAllFromFile()
        {
            var users = File.ReadAllLines(TechHubContext.userFile);
            foreach (var user in users)
            {
                TechHubContext.users.Add(JsonSerializer.Deserialize<User>(user));
            }
        }

        public void RefreshFile()
        {
            using StreamWriter streamWriter = new StreamWriter(TechHubContext.userFile, false);
            foreach (var user in TechHubContext.users)
            {
                streamWriter.WriteLine(JsonSerializer.Serialize(user));
            }
        }
    }
}