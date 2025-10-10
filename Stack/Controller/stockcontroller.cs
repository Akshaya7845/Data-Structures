using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using StockTrendApp.Model;
using StockTrendApp.View;
using System.Linq;

namespace StockTrendApp.Controller
{
    public class StockController
    {
        private Stack<StockPrice> stockHistory = new Stack<StockPrice>();
        private Stack<StockPrice> redoStack = new Stack<StockPrice>();
        private List<StockPrice> allData = new List<StockPrice>();

        private StockView view;

        public StockController(StockView view)
        {
            this.view = view;
        }
        public void LoadData(string fileName = "s&p.csv")
        {
            if (!File.Exists(fileName))
            {
                view.DisplayMessage($"File '{fileName}' not found in application directory.");
                return;
            }

            var lines = File.ReadAllLines(fileName);

            for (int i = 1; i < lines.Length; i++)
            {
                var line = lines[i];

                if (string.IsNullOrWhiteSpace(line)) continue;

                var cols = line.Split(',');

                if (cols.Length < 7)
                {
                    view.DisplayMessage($"Skipping malformed line {i + 1}: '{line}'");
                    continue;
                }

                try
                {
                    var stock = new StockPrice
                    {
                        Date = DateTime.Parse(cols[0]),
                        Open = string.IsNullOrWhiteSpace(cols[1]) ? 0.0m : decimal.Parse(cols[1], CultureInfo.InvariantCulture),
                        High = string.IsNullOrWhiteSpace(cols[2]) ? 0.0m : decimal.Parse(cols[2], CultureInfo.InvariantCulture),
                        Low = string.IsNullOrWhiteSpace(cols[3]) ? 0.0m : decimal.Parse(cols[3], CultureInfo.InvariantCulture),
                        Close = string.IsNullOrWhiteSpace(cols[4]) ? 0.0m : decimal.Parse(cols[4], CultureInfo.InvariantCulture),
                        Volume = string.IsNullOrWhiteSpace(cols[5]) ? 0 : long.Parse(cols[5]),
                        Name = cols[6]
                    };

                    stockHistory.Push(stock);
                    allData.Add(stock);
                }
                catch (FormatException fe)
                {
                    view.DisplayMessage($"Format error at line {i + 1}: '{line}' - {fe.Message}");
                }
                catch (Exception ex)
                {
                    view.DisplayMessage($"Unexpected error at line {i + 1}: {ex.Message}");
                }
            }

            view.DisplayMessage($"Loaded {allData.Count} stock records from '{fileName}'.");
        }

        public void Undo()
        {
            if (stockHistory.Count == 0)
            {
                view.DisplayMessage("Nothing to undo.");
                return;
            }

            Console.Write("Enter date to undo (yyyy-mm-dd): ");
            string input = Console.ReadLine();

            if (DateTime.TryParse(input, out DateTime targetDate))
            {
                // convert stack to list for searching
                var tempList = stockHistory.ToList();
                var itemToUndo = tempList.Find(s => s.Date.Date == targetDate.Date);
                if (itemToUndo != null)
                {
                    // remove from stack and rebuild it without the item
                    tempList.Remove(itemToUndo);
                    stockHistory = new Stack<StockPrice>(tempList); // rebuild stack
                    redoStack.Push(itemToUndo);
                    view.DisplayMessage($"Undo: Removed stock for {itemToUndo.Date.ToShortDateString()}");
                }
                else
                {
                    view.DisplayMessage($"No stock data found for {targetDate.ToShortDateString()}.");
                }
            }
            else
            {
                view.DisplayMessage("Invalid date format.");
            }
        }
        public void Redo()
        {
            if (redoStack.Count == 0)
            {
                view.DisplayMessage("Nothing to redo.");
                return;
            }

            Console.Write("Enter date to redo (yyyy-mm-dd): ");
            string input = Console.ReadLine();

            if (DateTime.TryParse(input, out DateTime targetDate))
            {
                var tempRedoList = redoStack.ToList();
                var itemToRedo = tempRedoList.Find(s => s.Date.Date == targetDate.Date);

                if (itemToRedo != null)
                {
                    tempRedoList.Remove(itemToRedo);
                    redoStack = new Stack<StockPrice>(tempRedoList); // rebuild redoStack
                    stockHistory.Push(itemToRedo);
                    view.DisplayMessage($"Redo: Restored stock for {itemToRedo.Date.ToShortDateString()}");
                }
                else
                {
                    view.DisplayMessage($"No redo data found for {targetDate.ToShortDateString()}.");
                }
            }
            else
            {
                view.DisplayMessage("Invalid date format.");
            }
        }


        public void ShowAll()
        {
            view.DisplayStockList(stockHistory);
        }
        public void ShowRange(int start, int end)
        {
            if (allData.Count == 0)
            {
                view.DisplayMessage("No data loaded.");
                return;
            }

            if (start < 1 || end < start || end > allData.Count)
            {
                view.DisplayMessage($"Invalid range. Please enter values between 1 and {allData.Count}.");
                return;
            }

            view.DisplayMessage($"Showing records {start} to {end} out of {allData.Count} total:");

            for (int i = start - 1; i < end; i++) 
            {
                var stock = allData[i];
                view.DisplayMessage(
                    $"{i + 1}. Date: {stock.Date.ToShortDateString()}, Open: {stock.Open}, High: {stock.High}, Low: {stock.Low}, Close: {stock.Close}, Volume: {stock.Volume}, Name: {stock.Name}");
            }
        }
        public void FindMaxMinInRange(DateTime start, DateTime end)
        {
            var filtered = allData.FindAll(s => s.Date >= start && s.Date <= end);
            if (filtered.Count == 0)
            {
                view.DisplayMessage("No data in range.");
                return;
            }
            decimal maxHigh = decimal.MinValue;
            decimal minLow = decimal.MaxValue;

            Stack<decimal> maxStack = new Stack<decimal>();
            Stack<decimal> minStack = new Stack<decimal>();

            foreach (var stock in filtered)
            {
                while (maxStack.Count > 0 && stock.High > maxStack.Peek())
                    maxStack.Pop();
                maxStack.Push(stock.High);

                while (minStack.Count > 0 && stock.Low < minStack.Peek())
                    minStack.Pop();
                minStack.Push(stock.Low);
            }

            maxHigh = maxStack.Peek();
            minLow = minStack.Peek();

            view.DisplayMessage($"Between {start.ToShortDateString()} and {end.ToShortDateString()}:");
            view.DisplayMessage($"Max High: {maxHigh}, Min Low: {minLow}");
        }
    }
}
