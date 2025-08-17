namespace Samai.ViewModels
{
    public class LeaveRequestViewModel
    {
        public string LeaveRequestId { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }  // From Employee table
        public string LeaveType { get; set; }
        public string Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; }
        public DateTime RequestDate { get; set; }
    }
}
