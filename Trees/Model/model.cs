using System;

namespace Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string JobTitle { get; set; }
        public string Division { get; set; }
        public int? ManagerId { get; set; }
        public double AnnualSalary { get; set; }
        public DateTime DateHired { get; set; }
        public string OfficeLocation { get; set; }

        public Employee(int id, string fullName, string jobTitle, string division,
                        int? managerId, double annualSalary, DateTime dateHired, string officeLocation)
        {
            Id = id;
            FullName = fullName;
            JobTitle = jobTitle;
            Division = division;
            ManagerId = managerId;
            AnnualSalary = annualSalary;
            DateHired = dateHired;
            OfficeLocation = officeLocation;
        }

        public override string ToString()
        {
            return $"{Id} - {FullName} | {JobTitle} in {Division} @ {OfficeLocation}";
        }
    }

    public class EmployeeNode
    {
        public Employee Value;
        public EmployeeNode LeftChild;
        public EmployeeNode RightChild;

        public EmployeeNode(Employee employee)
        {
            Value = employee;
        }
    }
}
