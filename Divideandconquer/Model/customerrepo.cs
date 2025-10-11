// Models/CustomerRepository.cs
using System;
using System.Collections.Generic;
using System.IO;

namespace MyApp.Models
{
    public class CustomerRepository
    {
        private List<Customer> _customers = new List<Customer>();

        public IReadOnlyList<Customer> Customers => _customers;

        public void LoadFromCsv(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                return;
            }

            using var reader = new StreamReader(filePath);
            string header = reader.ReadLine();  // skip header

            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = ParseCsvLine(line);
                if (parts.Length < 5) continue;

                Customer customer = new Customer
                {
                    CustomerId = parts[0].Trim('"'),
                    CustomerUniqueId = parts[1].Trim('"'),
                    CustomerZipCodePrefix = parts[2].Trim('"'),
                    CustomerCity = parts[3].Trim(),
                    CustomerState = parts[4].Trim()
                };

                _customers.Add(customer);
            }
        }

        private string[] ParseCsvLine(string line)
        {
            // simple split does not handle embedded commas in quoted fields.
            // for complex CSVs, use a CSV library like CsvHelper
            return line.Split(',');
        }

        // optional: Only needed if you sort in-place within the repository
        public void Swap(int i, int j)
        {
            Customer tmp = _customers[i];
            _customers[i] = _customers[j];
            _customers[j] = tmp;
        }
    }
}
