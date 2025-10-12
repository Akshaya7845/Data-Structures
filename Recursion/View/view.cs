using System;
using OrganizationApp.Controller;
using OrganizationApp.Model;

namespace OrganizationApp.View
{
    public class UserInterface
    {
        private readonly OrganizationManager orgManager;

        public UserInterface(OrganizationManager manager)
        {
            this.orgManager = manager;
        }

        public void ShowMainOptions()
        {
            while (true)
            {
                Console.WriteLine("\n-------------- recursive algorithm --------------");
                Console.WriteLine("1. show company org chart");
                Console.WriteLine("2. calculate factorial");
                Console.WriteLine("3. solve tower of hanoi");
                Console.WriteLine("4. exit");
                Console.Write("choose an option: ");

                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        var leader = orgManager.GetTopLeader();
                        Console.WriteLine("\n--- Organization Structure ---\n");
                        orgManager.PrintOrgChart(leader);
                        break;

                    case "2":
                        Console.Write("Enter a number to calculate factorial: ");
                        int number = int.Parse(Console.ReadLine());
                        Console.WriteLine($"Factorial of {number} is {orgManager.CalculateFactorial(number)}");
                        break;

                    case "3":
                        Console.Write("Enter number of disks: ");
                        int disks = int.Parse(Console.ReadLine());
                        orgManager.SolveTowerOfHanoi(disks, 'A', 'C', 'B');
                        break;

                    case "4":
                        Console.WriteLine("finished");
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}
