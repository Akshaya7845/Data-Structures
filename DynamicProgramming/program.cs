using System;
using ElectionDPApp.Controllers;
using ElectionDPApp.Views;

namespace ElectionDPApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var controller = new ElectionController();
            controller.LoadData("electioninfo.csv");

            var view = new ConsoleView(controller);
            view.DisplayMenu();
        }
    }
}
