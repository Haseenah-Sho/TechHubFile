using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.Models.Entities;

namespace TechHubFile.Repository.Interfaces
{
    public interface IBatchRepository
    {
        void AddToDb(Batch batch);
        int GenerateId();
        Batch? GetBatch(string name);
        void ReadAllFromFile();
        void RefreshFile();
        ICollection<Batch>? GetBatches();
        bool CheckBatch(string name);
    }
}