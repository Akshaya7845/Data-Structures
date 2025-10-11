using System;
using System.Collections.Generic;
using DataSortingApp.Entities;

namespace DataSortingApp.Views
{
    public class SaleRecordView
    {
        public void ShowResults(string sortingMethod, List<SaleRecord> records, long elapsedMilliseconds)
        {
            Console.WriteLine($"\n=== {sortingMethod} ===");
            Console.WriteLine($"Time Taken: {elapsedMilliseconds} ms");
            Console.WriteLine("Top 3 Records:");

            for (int i = 0; i < Math.Min(3, records.Count); i++)
            {
                var r = records[i];
                Console.WriteLine($"{r.TransactionId,-5} | {r.UserName,-15} | {r.Age,-3} | {r.Country,-10} | {r.ProductCategory,-15} | {r.PurchaseAmount,10:C} | {r.PaymentMethod,-15} | {r.TransactionDate:yyyy-MM-dd}");
            }
        }
    }
}
