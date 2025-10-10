using System;
using StockTrendApp.Controller;
using StockTrendApp.View;

namespace StockTrendApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var view = new StockView();
            var controller = new StockController(view);

            controller.LoadData("s&p.csv");

            string command;
            do
            {
                Console.WriteLine("\nCommands: show, undo, redo, maxmin, exit");
                Console.Write("Enter command: ");
                command = Console.ReadLine()?.Trim().ToLower();

                switch (command)
                {
                    case "show":
                        Console.Write("Do you want to show all data? (yes/no): ");
                        string showAllAnswer = Console.ReadLine()?.Trim().ToLower();

                        if (showAllAnswer == "yes")
                        {
                            controller.ShowAll();
                        }
                        else if (showAllAnswer == "no")
                        {
                            try
                            {
                                Console.Write("Enter start index (1-based): ");
                                int start = int.Parse(Console.ReadLine());

                                Console.Write("Enter end index (1-based): ");
                                int end = int.Parse(Console.ReadLine());

                                controller.ShowRange(start, end);
                            }
                            catch
                            {
                                Console.WriteLine("Invalid input. Please enter valid integers.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid input. Please type 'yes' or 'no'.");
                        }
                        break;

                    case "undo":
                        controller.Undo();
                        break;

                    case "redo":
                        controller.Redo();
                        break;

                    case "maxmin":
                        try
                        {
                            Console.Write("Enter start date (yyyy-mm-dd): ");
                            var startDate = DateTime.Parse(Console.ReadLine());

                            Console.Write("Enter end date (yyyy-mm-dd): ");
                            var endDate = DateTime.Parse(Console.ReadLine());

                            controller.FindMaxMinInRange(startDate, endDate);
                        }
                        catch
                        {
                            Console.WriteLine("Invalid date format.");
                        }
                        break;

                    case "exit":
                        break;

                    default:
                        Console.WriteLine("Invalid command.");
                        break;
                }

            } while (command != "exit");

            Console.WriteLine("Finished");
        }
    }
}
