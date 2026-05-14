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
    public class BatchService : IBatchService
    {
        IBatchRepository batchRepository = new BatchRepository();
        IUserRepository userRepository = new UserRepisitory();
        public BatchResponse? CreateBatch(BatchRequest batchRequest)
        {
            var batchExist = batchRepository.CheckBatch(batchRequest.Name);
            if (batchExist)
            {
                return null;
            }
            var batchId = batchRepository.GenerateId();
            Batch batch = new Batch(batchId, batchRequest.Name, batchRequest.ResumptionDate, userRepository.GetCurrentUser());

            batchRepository.AddToDb(batch);
            BatchResponse batchResponse = new BatchResponse
            {
                Name = batch.Name,
                ResumptionDate = batch.ResumptionDate
            };
            return batchResponse;
            
        }

        public Batch? GetBatch(string batchName)
        {
            return batchRepository.GetBatch(batchName);
        }

        public ICollection<Batch> GetBatches()
        {
            return batchRepository.GetBatches();
        }

        public void ReadAllFromFile()
        {
            batchRepository.ReadAllFromFile();
        }
    }
}