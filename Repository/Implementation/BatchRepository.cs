using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using TechHubFile.Context;
using TechHubFile.Models.Entities;
using TechHubFile.Repository.Interfaces;

namespace TechHubFile.Repository.Implementation
{
    public class BatchRepository : IBatchRepository
    {
        public void AddToDb(Batch batch)
        {
            TechHubContext.batches.Add(batch);
            using (StreamWriter streamWriter = new StreamWriter(TechHubContext.batchFile, true))
            {
                streamWriter.WriteLine(JsonSerializer.Serialize(batch));
            }
        }

        public bool CheckBatch(string name)
        {
            foreach (var batch in TechHubContext.batches)
            {
                if (batch.Name == name)
                {
                    return true;
                }
            }
            return false;
        }

        public int GenerateId()
        {
            return TechHubContext.batches.Count + 1;
        }

        public Batch? GetBatch(string name)
        {
            foreach (var batch in TechHubContext.batches)
            {
                if (batch.Name == name)
                {
                    return batch;
                }
            }
            return null;
        }

        public ICollection<Batch>? GetBatches()
        {
            return TechHubContext.batches;
        }

        public void ReadAllFromFile()
        {
            var batches = File.ReadAllLines(TechHubContext.batchFile);
            foreach (var batch in batches)
            {
                TechHubContext.batches.Add(JsonSerializer.Deserialize<Batch>(batch));
            }
        }

        public void RefreshFile()
        {
            using (StreamWriter streamWriter = new StreamWriter(TechHubContext.batchFile, false))
            {
                foreach (var batch in TechHubContext.batches)
                {
                    streamWriter.WriteLine(JsonSerializer.Serialize(batch));
                }
            }
        }
    }
}