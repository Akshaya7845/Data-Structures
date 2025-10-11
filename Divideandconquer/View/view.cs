using System;
using System.Collections.Generic;
using MyApp.Models;
namespace MyApp.Views
{
    public class CustomerView
    {
        public void ShowMenu()
        {
            Console.WriteLine("\nOptions:");
            Console.WriteLine("1. Show all data");
            Console.WriteLine("2. Do you want Merge Sort");
            Console.WriteLine("3. Do you want Quick Sort");
            Console.WriteLine("4. Do you want Binary Search");
            Console.WriteLine("5. Exit");
        }

        public int PromptForOption()
        {
            Console.Write("Your choice: ");
            if (int.TryParse(Console.ReadLine(), out int opt))
                return opt;
            return -1;
        }

        public void DisplayCustomers(IEnumerable<Customer> customers)
        {
            Console.WriteLine("\"customer_id\",\"customer_unique_id\",\"customer_zip_code_prefix\",\"customer_city\",\"customer_state\"");
            foreach (var c in customers)
            {
                Console.WriteLine(c.ToString());
            }
        }

        public (string, string) PromptForTwoSortColumns()
        {
            Console.WriteLine("Enter first sort column:");
            string col1 = Console.ReadLine()?.Trim().ToLower();

            Console.WriteLine("Enter second sort column:");
            string col2 = Console.ReadLine()?.Trim().ToLower();

            return (col1, col2);
        }

        public (int start, int end) PromptForRange()
        {
            Console.Write("Enter start index (e.g., 1): ");
            int start = int.TryParse(Console.ReadLine(), out int s) ? s : 1;

            Console.Write("Enter end index (e.g., 20): ");
            int end = int.TryParse(Console.ReadLine(), out int e) ? e : 20;

            return (start, end);
        }

        public Customer PromptForSearchKey()
        {
            Console.WriteLine("Enter CustomerId to search:");
            string id = Console.ReadLine();
            return new Customer { CustomerId = id };
        }

        public void ShowSearchResult(Customer c)
        {
            if (c != null)
                Console.WriteLine("Found: " + c.ToString());
            else
                Console.WriteLine("Not found.");
        }
    }
}
