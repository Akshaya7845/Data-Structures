using System;
using System.Collections.Generic;
using StockTrendApp.Model;

namespace StockTrendApp.View
{
    public class StockView
    {
        public void DisplayStock(StockPrice stock)
        {
            Console.WriteLine(stock.ToString());
        }

        public void DisplayStockList(IEnumerable<StockPrice> stocks)//ienumerable is used for all the list ,stack,array like all colections
        {
            foreach (var stock in stocks)
            {
                DisplayStock(stock);
            }
        }

        public void DisplayMessage(string message)
        {
            Console.WriteLine(message);
        }
    }
}
