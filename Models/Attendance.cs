namespace Samai.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; }
        public string EmployeeId { get; set; } 
        public DateTime Date { get; set; }
        public DateTime PunchInTime { get; set; }
        public DateTime PunchOutTime { get; set; }
        public string Status { get; set; }
    }
}