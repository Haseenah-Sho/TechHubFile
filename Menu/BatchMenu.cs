using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubFile.DTO;
using TechHubFile.Service.Implementation;
using TechHubFile.Service.Interfaces;

namespace TechHubFile.Menu
{
    public partial class MainMenu
    {
            
        public void BatchMgtMenu()
        {
            
            Console.WriteLine("...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. Create batch\n2. View batch details \n3. View all batches\n4.Go back");
            string option = Console.ReadLine();
            if (option == "1")
            {
                CreateBatchMenu();
                BatchMgtMenu();
            }
            else if (option == "2")
            {
                ViewBatchDetails();
                BatchMgtMenu();
            }
            else if (option == "3")
            {
                ViewAllBatches();
                BatchMgtMenu();
            }
            else if (option == "4")
            {
                MdStart();
            }
            else
            {
                Console.WriteLine("Incorrect input");
                BatchMgtMenu();
            }
        }

        public void CreateBatchMenu()
        {
            Console.Write("Enter batch name: ");
            string batchName = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(batchName))
            {
                Console.Write("Enter a valid input: ");
                batchName = Console.ReadLine();
            }
            Console.Write("Enter batch resumption date (mm/dd/year) : ");
            DateTime batchResumptionDate = DateTime.Parse(Console.ReadLine());
            while(batchResumptionDate <  DateTime.UtcNow)
            {
                Console.Write("Enter a valid date: ");
                batchResumptionDate = DateTime.Parse(Console.ReadLine());
            }
            BatchRequest batchRequest = new BatchRequest
            {
                Name = batchName,
                ResumptionDate = batchResumptionDate
            };
            var response = batchService.CreateBatch(batchRequest);
            if (response == null)
            {
                Console.WriteLine("Batch creation unsuccessful");
            }
            else
            {
                Console.WriteLine("Batch creation successful");
            }
        }
        public void ViewBatchDetails()
        {
            Console.Write("Enter batch name: ");
            string batchName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(batchName))
            {
                Console.WriteLine("Enter a valid batch name");
                ViewBatchDetails();
            }       
            var response = batchService.GetBatch(batchName);
            if (response == null)
            {
                Console.WriteLine("Batch not found");
            }
            else
            {
                Console.WriteLine($"Batch :\t{response.Id}\t{response.Name}\t{response.ResumptionDate}");
            }
        }
        public void ViewAllBatches()
        {
            var batch = batchService.GetBatches();
            if (batch.Count == 0)
            {
                Console.WriteLine("Batch not available");
            }
            else
            {
                foreach (var item in batch)
                {
                    Console.WriteLine($"{item.Id}\t{item.Name}\t{item.ResumptionDate.ToString("dddd,dd MM yyyy")}");
                }
            }
        }
    }
}