using System;

namespace DataSortingApp.Entities
{
    public class SaleRecord
    {
        public int TransactionId { get; set; }           // Transaction_ID
        public string UserName { get; set; }             // User_Name
        public int Age { get; set; }                      // Age
        public string Country { get; set; }               // Country
        public string ProductCategory { get; set; }      // Product_Category
        public double PurchaseAmount { get; set; }       // Purchase_Amount
        public string PaymentMethod { get; set; }         // Payment_Method
        public DateTime TransactionDate { get; set; }    // Transaction_Date
    }
}
