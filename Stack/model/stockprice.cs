using System;

namespace StockTrendApp.Model
{
    public class StockPrice
    {
        public DateTime Date { get; set; }
        public decimal Open { get; set; }
        public decimal High { get; set; }
        public decimal Low { get; set; }
        public decimal Close { get; set; }
        public long Volume { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return $"{Date.ToShortDateString()} - Open: {Open}, High: {High}, Low: {Low}, Close: {Close}, Volume: {Volume}, Name: {Name}";
        }
    }
}