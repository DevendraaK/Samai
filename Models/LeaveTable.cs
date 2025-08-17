namespace Samai.Models
{
    public class LeaveTable
    {
        public int LeaveTableId { get; set; }
        public string EmployeeId { get; set; }

        public decimal TotalLeaves {  get; set; } 
        public decimal AvailableLeaves {  get; set; } 

        public decimal TotalCasualLeave { get; set; } 
        public decimal AvailableCasualLeave { get; set; } 

        public decimal TotalMedicalLeave { get; set; } 
        public decimal AvailableMedicalLeave { get; set; } 

        public decimal TotalEarnedLeave { get; set; } 
        public decimal AvailableEarnedLeave { get; set; } 

    }
}