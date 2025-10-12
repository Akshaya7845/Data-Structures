using System;
using ElectionDPApp.Controllers;

namespace ElectionDPApp.Views
{
    public class ConsoleView
    {
        private readonly ElectionController controller;

        public ConsoleView(ElectionController controller)
        {
            this.controller = controller;
        }

        public void DisplayMenu()
        {
            while (true)
            {
                Console.WriteLine("\nElection Dynamic Programming System");
                Console.WriteLine("1. Optimize Votes with Budget (Knapsack)");
                Console.WriteLine("2. Compare Party Names (LCS)");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter your campaign budget: ");
                        double budget = double.Parse(Console.ReadLine());
                        int maxVotes = controller.Knapsack(budget);
                        Console.WriteLine($"Maximum Votes within Budget: {maxVotes}");
                        break;

                    case "2":
                        Console.Write("Enter first party name: ");
                        string s1 = Console.ReadLine();
                        Console.Write("Enter second party name: ");
                        string s2 = Console.ReadLine();
                        int lcsLength = controller.LCS(s1, s2);
                        Console.WriteLine($"Longest Common Subsequence Length: {lcsLength}");
                        break;

                    case "3":
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}
