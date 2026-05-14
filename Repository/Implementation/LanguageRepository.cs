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
    public class LanguageRepository : ILanguageRepository
    {
        public void AddToDb(Language language)
        {
            TechHubContext.languages.Add(language);
            using (StreamWriter streamWriter = new StreamWriter(TechHubContext.languageFile, true))
            {
                streamWriter.WriteLine(JsonSerializer.Serialize(language));
            }
        }

        public bool CheckLanguage(string name)
        {
            foreach (var language in TechHubContext.languages)
            {
                if (language.Name == name)
                {
                    return true;
                }
            }
            return false;
        }

        public int GenerateId()
        {
            return TechHubContext.languages.Count + 1;
        }

        public ICollection<Language>? GetLanguages()
        {
            return TechHubContext.languages;
        }

        public void ReadAllFromFile()
        {
            var languages = File.ReadAllLines(TechHubContext.languageFile);
            foreach (var language in languages)
            {
                TechHubContext.languages.Add(JsonSerializer.Deserialize<Language>(language));
            }
        }

        public void RefreshFile()
        {
            using (StreamWriter streamWriter = new StreamWriter(TechHubContext.languageFile, false))
            {
                foreach (var language in TechHubContext.languages)
                {
                    streamWriter.WriteLine(JsonSerializer.Serialize(language));
                }
            }
        }
    }
}