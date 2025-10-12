using System;
using System.Collections.Generic;
using System.IO;
using Hashing.Model;
using Hashing.Controller;
using Hashing.View;

namespace Hashing
{
    class Program
    {
        static void Main(string[] args)
        {
            var manager = new PurchaseHashManager();
            var display = new CustomerDisplay();

            string[] lines = File.ReadAllLines("shoppings.csv");

            for (int i = 1; i < lines.Length; i++)
            {
                string[] fields = lines[i].Split(',');

                Shopper customer = new Shopper
                {
                    CustomerId = int.Parse(fields[0]),
                    Age = int.Parse(fields[1]),
                    Gender = fields[2],
                    ItemPurchased = fields[3],
                    Category = fields[4],
                    PurchaseAmount = double.Parse(fields[5]),
                    Location = fields[6],
                    Size = fields[7],
                    Color = fields[8],
                    Season = fields[9],
                    ReviewRating = double.Parse(fields[10]),
                    SubscriptionStatus = fields[11],
                    ShippingType = fields[12],
                    DiscountApplied = fields[13],
                    PromoCodeUsed = fields[14],
                    PreviousPurchases = int.Parse(fields[15]),
                    PaymentMethod = fields[16],
                    FrequencyOfPurchases = fields[17]
                };

                manager.AddWithChaining(customer);
                manager.AddWithLinearProbing(customer);
            }

            Console.WriteLine("--------- customer lookup system ---------------");

            while (true)
            {
                Console.Write("\nenter customer ID to search 0 to quit: ");
                int inputId = int.Parse(Console.ReadLine());
                if (inputId == 0) break;

                var chainMatches = manager.FindInChaining(inputId);
                display.DisplayChainedResults(chainMatches);

                var probeMatch = manager.FindWithLinearProbing(inputId);
                display.DisplayProbingResult(probeMatch);
            }
        }
    }
}
