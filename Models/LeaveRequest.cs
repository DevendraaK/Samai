using System.ComponentModel.DataAnnotations;

namespace Samai.Models
{
    public class LeaveRequest
    {
        [Key]
        public string LeaveRequestId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string EmployeeId { get; set; }

        [Required]
        public string ManagerId { get; set; }

        [Required]
        public DateTime RequestDate { get; set; } = DateTime.Now;

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        public string LeaveType { get; set; }

        public string? Reason { get; set; }

        [Required]
        public string Status { get; set; }
        public string? FirstApproverId { get; set; }
        public DateTime? FirstApprovalDate { get; set; }

        public string? SecondApproverId { get; set; }
        public DateTime? SecondApprovalDate { get; set; }

        public string? ApprovedById { get; set; }
        public DateTime? ApprovalDate { get; set; }

        public string? ManagerComments { get; set; }

        // Navigation properties
        public Employee Employee { get; set; }
        public Employee Manager { get; set; }
        public decimal Duration { get; set; }
    }

    public enum LeaveStatus
    {
        Pending,
        Approved,
        Rejected
    }
}
