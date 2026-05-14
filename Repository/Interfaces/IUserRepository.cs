using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.Models.Entities;

namespace TechHubFile.Repository.Interfaces
{
    public interface IUserRepository
    {
        public void AddToDb(User user);
        public int GenerateId();
        bool IsExist(string email);
        User? GetUser(string email);
        void AddCurrentUserToDb(string email);
        string GetCurrentUser();
        public void ReadAllFromFile();
        public void RefreshFile();
    }
}