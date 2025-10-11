using System;
using Controllers;

namespace Views
{
    public class EmployeeInterface
    {
        private readonly EmployeeBST _employeeTree;

        public EmployeeInterface(EmployeeBST employeeTree)
        {
            _employeeTree = employeeTree;
        }

        public void ShowMenu()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n---Employee Tree Menu----");
                Console.WriteLine("1) In-Order Traversal");
                Console.WriteLine("2) Pre-Order Traversal");
                Console.WriteLine("3) Post-Order Traversal");
                Console.WriteLine("4) Search Employee by ID");
                Console.WriteLine("0) Exit");
                Console.Write("Enter your choice: ");

                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        _employeeTree.TraverseInOrder();
                        break;
                    case "2":
                        _employeeTree.TraversePreOrder();
                        break;
                    case "3":
                        _employeeTree.TraversePostOrder();
                        break;
                    case "4":
                        Console.Write("Enter Employee ID to search: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            var employee = _employeeTree.Search(id);
                            Console.WriteLine(employee != null
                                ? employee.ToString()
                                : "Employee not found.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid ID. Please enter a valid number.");
                        }
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }
    }
}
