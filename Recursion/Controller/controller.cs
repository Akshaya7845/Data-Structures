using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OrganizationApp.Model;

namespace OrganizationApp.Controller
{
    public class OrganizationManager
    {
        public List<TeamMember> Members { get; private set; } = new List<TeamMember>();

        public void LoadTeamData(string csvFile)
        {
            var lines = File.ReadAllLines(csvFile).Skip(1); 

            foreach (var line in lines)
            {
                var values = line.Split(',');

                var member = new TeamMember
                {
                    Id = int.Parse(values[0]),
                    FullName = values[1],
                    JobTitle = values[2],
                    Department = values[3],
                    ReportsToId = string.IsNullOrEmpty(values[4]) ? (int?)null : int.Parse(values[4]),
                    Salary = double.Parse(values[5]),
                    HiredDate = DateTime.Parse(values[6]),
                    OfficeLocation = values[7]
                };

                Members.Add(member);
            }

            foreach (var member in Members)
            {
                if (member.ReportsToId.HasValue)
                {
                    var manager = Members.FirstOrDefault(m => m.Id == member.ReportsToId.Value);
                    manager?.DirectReports.Add(member);
                }
            }
        }

        public TeamMember GetTopLeader()
        {
            return Members.FirstOrDefault(m => m.ReportsToId == null);
        }

        public void PrintOrgChart(TeamMember person, int level = 0)
        {
            Console.WriteLine($"{new string(' ', level * 3)} {person.FullName} ({person.JobTitle})");

            foreach (var report in person.DirectReports)
            {
                PrintOrgChart(report, level + 1);
            }
        }

        public int CalculateFactorial(int number)
        {
            if (number == 0 || number == 1) return 1;
            return number * CalculateFactorial(number - 1);
        }

        public void SolveTowerOfHanoi(int disks, char source, char destination, char helper)
        {
            if (disks == 1)
            {
                Console.WriteLine($"Move disk 1 from {source} -> {destination}");
                return;
            }

            SolveTowerOfHanoi(disks - 1, source, helper, destination);
            Console.WriteLine($"Move disk {disks} from {source} -> {destination}");
            SolveTowerOfHanoi(disks - 1, helper, destination, source);
        }
    }
}
