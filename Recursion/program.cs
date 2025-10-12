using System;
using OrganizationApp.Controller;
using OrganizationApp.View;

namespace OrganizationApp
{
    class MainClass
    {
        static void Main(string[] args)
        {
            var manager = new OrganizationManager();
            manager.LoadTeamData("recursion.csv");

            var ui = new UserInterface(manager);
            ui.ShowMainOptions();
        }
    }
}
