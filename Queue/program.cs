using System;
using Models;
using Controllers;

class Program
{
    static void Main()
    {
        var controller = new QueueController();
        controller.LoadFromCSV("sample.csv");

        while (true)
        {
            Console.WriteLine("\n1. Add Request");
            Console.WriteLine("2. Process FIFO");
            Console.WriteLine("3. Process Priority");
            Console.WriteLine("4. Process Circular");
            Console.WriteLine("5. Process Deque Front");
            Console.WriteLine("6. Process Deque Rear");
            Console.WriteLine("7. Show All FIFO");
            Console.WriteLine("8. Exit");
            Console.Write("Choose: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Author ID: ");
                    string author = Console.ReadLine();
                    Console.Write("Text: ");
                    string text = Console.ReadLine();
                    var req = new CustomerRequest(DateTime.Now.Ticks, author, true, DateTime.Now, text);
                    controller.AddRequest(req);
                    break;

                case "2": controller.ProcessFIFO(); break;
                case "3": controller.ProcessPriority(); break;
                case "4": controller.ProcessCircular(); break;
                case "5": controller.ProcessDequeFront(); break;
                case "6": controller.ProcessDequeRear(); break;
                case "7": controller.ShowAllFIFO(); break;
                case "8": return;
            }
        }
    }
}