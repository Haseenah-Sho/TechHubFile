using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.DTO;
using TechHubFile.Models.Entities;

namespace TechHubFile.Service.Interfaces
{
    public interface IBatchService
    {
        BatchResponse? CreateBatch(BatchRequest batchRequest);
        Batch? GetBatch(string batchName);
        ICollection<Batch> GetBatches();
        void ReadAllFromFile();
    }
}