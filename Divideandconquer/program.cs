using System;
using MyApp.Controllers;
using MyApp.Models;
using MyApp.Views;

namespace MyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string csvPath = "olist_customer_dataset.csv";
            var repo = new CustomerRepository();//object to data load and store
            var view = new CustomerView();//user input options
            var controller = new CustomerController(repo, view);//created an object to pass repo and view 
            controller.Run(csvPath);
        }
    }
}
