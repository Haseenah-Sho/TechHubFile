using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.DTO;
using TechHubFile.Models.Entities;
using TechHubFile.Repository.Implementation;
using TechHubFile.Repository.Interfaces;
using TechHubFile.Service.Interfaces;

namespace TechHubFile.Service.Implementation
{
    public class LanguageService : ILanguageService
    {
        IUserRepository userRepository = new UserRepisitory();
        ILanguageRepository languageRepository = new LanguageRepository();
        public LanguageResponse? CreateLanguage(LanguageRequest languageRequest)
        {
            var languageExist = languageRepository.CheckLanguage(languageRequest.Name);
            if (languageExist)
            {
                return null;
            }
            var languageId = languageRepository.GenerateId();
            Language language = new Language(languageId, languageRequest.Name,userRepository.GetCurrentUser());
            languageRepository.AddToDb(language);
            LanguageResponse languageResponse = new LanguageResponse()
            {
                Id = language.Id,
                Name = language.Name,
            };
            return languageResponse;
        }

        public ICollection<Language> GetLanguages()
        {
            return languageRepository.GetLanguages();
        }

        public void ReadAllFromFile()
        {
            languageRepository.ReadAllFromFile();
        }
    }
}