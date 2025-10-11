using System;
using System.Collections.Generic;
using DataSortingApp.Controllers;
using DataSortingApp.Views;
using DataSortingApp.Entities;

namespace DataSortingApp
{
    internal class Program
    {
        static void Main()
        {
            try
            {
                var controller = new TransactionManager();
                var view = new SaleRecordView();
                var path = "ecommerce_transactions.csv";

                var transactions = controller.LoadSaleRecords(path);
                Console.WriteLine($"Loaded {transactions.Count} transactions.");

                var (bubble, t1) = controller.BubbleSortByTransactionDate(new List<SaleRecord>(transactions));
                view.ShowResults("Bubble Sort by Transaction Date", bubble, t1);

                var (quick, t2) = controller.QuickSortByPurchaseAmount(new List<SaleRecord>(transactions));
                view.ShowResults("Quick Sort by Purchase Amount", quick, t2);

                var (merge, t3) = controller.MergeSortByUserName(new List<SaleRecord>(transactions));
                view.ShowResults("Merge Sort by User Name", merge, t3);

                var (heap, t4) = controller.HeapSortByCountry(new List<SaleRecord>(transactions));
                view.ShowResults("Heap Sort by Country", heap, t4);

                Console.WriteLine("\nSorting comparison completed!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred: {ex.Message}");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
