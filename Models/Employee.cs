using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace Samai.Models
{
    public class Employee
    {
        public string EmployeeId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string CurrentPosition { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public DateOnly DateofJoining { get; set; }
        public string ManagerName { get; set; }
        public string ProjectName { get; set; }
        public string TeamName { get; set; }
        public string AadharNumber { get; set; }
        public string ContactNumber { get; set; }
        public string Address { get; set; }
        public string PanNumber { get; set; }
        public string CurrentCTC { get; set; }
        public string FatherName { get; set; }
        public string HighestEducation { get; set; }
        public string BankName { get; set; }
        public string BankAccountNumber { get; set; }
        public string IsActive { get; set; }
        public string UANNumber { get; set; }
        public string OtherContactNumber { get; set; }
        public string RelationAssociatedWithContactNumber { get; set; }

        [ForeignKey("Manager")]
        public string? ManagerId { get; set; }
        public Employee? Manager { get; set; }

        public ICollection<Employee> TeamMembers { get; set; } = new List<Employee>();
        public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    }
}