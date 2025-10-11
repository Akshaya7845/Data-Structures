using System;
using Controllers;
using Views;

namespace App
{
    class EntryPoint
    {
        static void Main(string[] args)
        {
            var employeeTree = new EmployeeBST();
            employeeTree.ImportFromCsv("OrganisationData.csv"); 

            var ui = new EmployeeInterface(employeeTree);
            ui.ShowMenu();
        }
    }
}
