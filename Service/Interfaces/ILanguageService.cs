using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.DTO;
using TechHubFile.Models.Entities;

namespace TechHubFile.Service.Interfaces
{
    public interface ILanguageService
    {
        LanguageResponse? CreateLanguage(LanguageRequest languageRequest);
        ICollection<Language> GetLanguages();
        void ReadAllFromFile();
    }
}