using System;

namespace Models
{
    public class Transaction
    {
        public int TransactionID { get; set; }
        public string UserName { get; set; }
        public int Age { get; set; }
        public string Country { get; set; }
        public string ProductCategory { get; set; }
        public double PurchaseAmount { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}