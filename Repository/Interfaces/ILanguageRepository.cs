using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.Models.Entities;

namespace TechHubFile.Repository.Interfaces
{
    public interface ILanguageRepository
    {
        void AddToDb(Language language);
        int GenerateId();
        void ReadAllFromFile();
        void RefreshFile();
        ICollection<Language>? GetLanguages();
        bool CheckLanguage(string name);
    }
}