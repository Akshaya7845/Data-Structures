using System;
using System.IO;
using Models;

namespace Controllers
{
    public class EmployeeBST
    {
        private EmployeeNode _root;

        public void Add(Employee employee)
        {
            _root = Insert(_root, employee);
        }

        private EmployeeNode Insert(EmployeeNode node, Employee employee)
        {
            if (node == null)
                return new EmployeeNode(employee);

            if (employee.Id < node.Value.Id)
                node.LeftChild = Insert(node.LeftChild, employee);
            else if (employee.Id > node.Value.Id)
                node.RightChild = Insert(node.RightChild, employee);

            return node;
        }

        public Employee Search(int employeeId)
        {
            var resultNode = SearchNode(_root, employeeId);
            return resultNode?.Value;
        }

        private EmployeeNode SearchNode(EmployeeNode node, int id)
        {
            if (node == null || node.Value.Id == id)
                return node;

            return id < node.Value.Id
                ? SearchNode(node.LeftChild, id)
                : SearchNode(node.RightChild, id);
        }

        public void TraverseInOrder()
        {
            InOrder(_root);
        }

        private void InOrder(EmployeeNode node)
        {
            if (node == null) return;

            InOrder(node.LeftChild);
            Console.WriteLine(node.Value);
            InOrder(node.RightChild);
        }

        public void TraversePreOrder()
        {
            PreOrder(_root);
        }

        private void PreOrder(EmployeeNode node)
        {
            if (node == null) return;

            Console.WriteLine(node.Value);
            PreOrder(node.LeftChild);
            PreOrder(node.RightChild);
        }

        public void TraversePostOrder()
        {
            PostOrder(_root);
        }

        private void PostOrder(EmployeeNode node)
        {
            if (node == null) return;

            PostOrder(node.LeftChild);
            PostOrder(node.RightChild);
            Console.WriteLine(node.Value);
        }

        public void ImportFromCsv(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("CSV file not found.");
                return;
            }

            var lines = File.ReadAllLines(filePath);

            for (int i = 1; i < lines.Length; i++) // assuming first line is header
            {
                var cols = lines[i].Split(',');

                int id = int.Parse(cols[0]);
                string name = cols[1];
                string jobTitle = cols[2];
                string division = cols[3];
                int? managerId = string.IsNullOrWhiteSpace(cols[4]) ? (int?)null : int.Parse(cols[4]);
                double salary = double.Parse(cols[5]);
                DateTime hireDate = DateTime.Parse(cols[6]);
                string location = cols[7];

                var employee = new Employee(id, name, jobTitle, division, managerId, salary, hireDate, location);
                Add(employee);
            }
        }
    }
}
