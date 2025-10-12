using System;
using System.IO;
using System.Globalization;
using Models;
using Views;
using System.Collections.Generic;

namespace Controllers
{
    public class QueueController
    {
        private SimpleQueue fifo = new SimpleQueue();
        private CircularQueue circular = new CircularQueue(5);
        private PriorityQueue priority = new PriorityQueue();
        private Deque deque = new Deque();
        private QueueView view = new QueueView();
        public void LoadFromCSV(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("CSV not found!");
                return;
            }

            var lines = File.ReadAllLines(path);

            for (int i = 1; i < lines.Length; i++)
            {
                try
                {
                    // handle quoted commas and split safely
                    var p = SplitCsvLine(lines[i]);

                    if (p.Length < 5)
                    {
                        Console.WriteLine($"Skipping malformed line: {lines[i]}");
                        continue;
                    }

                    if (!long.TryParse(p[0], out long tweetId))
                    {
                        Console.WriteLine($"Invalid Tweet ID: {p[0]}");
                        continue;
                    }

                    string author = p[1];

                    if (!bool.TryParse(p[2], out bool inbound))
                    {
                        Console.WriteLine($"Invalid inbound value: {p[2]}");
                        continue;
                    }

                    if (!DateTime.TryParseExact(
                            p[3],
                            "ddd MMM dd HH:mm:ss K yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out DateTime created))
                    {
                        Console.WriteLine($"Invalid date format: {p[3]}");
                        continue;
                    }

                    string text = p[4];

                    var req = new CustomerRequest(tweetId, author, inbound, created, text);

                    fifo.Enqueue(req);
                    circular.Enqueue(req);
                    priority.Enqueue(req);
                    deque.AddRear(req);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error parsing line {i}: {lines[i]}");
                    Console.WriteLine("Reason: " + ex.Message);
                }
            }

            Console.WriteLine("CSV data loaded successfully!");
        }


        public void AddRequest(CustomerRequest req)
        {
            fifo.Enqueue(req);
            circular.Enqueue(req);
            priority.Enqueue(req);
            deque.AddRear(req);
        }

        public void ProcessFIFO() => view.DisplayAction("FIFO Processed", fifo.Dequeue());
        public void ProcessPriority() => view.DisplayAction("Priority Processed", priority.Dequeue());
        public void ProcessCircular() => view.DisplayAction("Circular Processed", circular.Dequeue());
        public void ProcessDequeFront() => view.DisplayAction("Deque Front Processed", deque.RemoveFront());
        public void ProcessDequeRear() => view.DisplayAction("Deque Rear Processed", deque.RemoveRear());

        public void ShowAllFIFO() => view.DisplayAll(fifo.GetAll());
        

        private string[] SplitCsvLine(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            string current = "";

            foreach (char c in line)
            {
                if (c == '"' && !inQuotes)
                {
                    inQuotes = true;
                    continue;
                }
                if (c == '"' && inQuotes)
                {
                    inQuotes = false;
                    continue;
                }

                if (c == ',' && !inQuotes)
                {
                    result.Add(current);
                    current = "";
                }
                else
                {
                    current += c;
                }
            }

            result.Add(current); // add last field
            return result.ToArray();
        }
    }

}
