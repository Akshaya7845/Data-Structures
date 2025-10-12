using System;
using System.Collections.Generic;

namespace OrganizationApp.Model
{
    public class TeamMember
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string JobTitle { get; set; }
        public string Department { get; set; }
        public int? ReportsToId { get; set; }
        public double Salary { get; set; }
        public DateTime HiredDate { get; set; }
        public string OfficeLocation { get; set; }

        public List<TeamMember> DirectReports { get; set; } = new List<TeamMember>();
    }
}
