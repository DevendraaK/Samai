using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Samai.Data;
using Samai.Models;
using System.Security.Claims;

namespace Samai.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var today = DateTime.Today;

            var attendance = _context.Attendances
                .FirstOrDefault(a => a.EmployeeId == employeeId && a.Date.Date == today);

            var leaveBalance = _context.LeaveTables
                .FirstOrDefault(l => l.EmployeeId == employeeId);

            ViewBag.PunchInTime = attendance?.PunchInTime.ToString("HH:mm") ?? "Not Punched In";
            ViewBag.PunchOutTime = attendance?.PunchOutTime.ToString("HH:mm") ?? "Not Punched Out";
            ViewBag.ShowPunchIn = attendance == null;
            ViewBag.ShowPunchOut = attendance != null && attendance.PunchOutTime == new DateTime(1753, 1, 1);
            ViewBag.AvailableCasualLeave = leaveBalance?.AvailableCasualLeave.ToString("0.0") ?? "0.0";

            var attendanceHistory = _context.Attendances
        .Where(a => a.EmployeeId == employeeId)
        .OrderByDescending(a => a.Date)
        .Take(30)
        .ToList();

            ViewBag.AttendanceHistory = attendanceHistory;

            return View();

        }

        //[HttpPost]
        //public IActionResult PunchIn()
        //{
        //    var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    var today = DateTime.Today;

        //    if (_context.Attendances.Any(a => a.EmployeeId == employeeId && a.Date.Date == today))
        //    {
        //        TempData["ErrorMessage"] = "You have already punched in today";
        //        return RedirectToAction("Index");
        //    }

        //    _context.Attendances.Add(new Attendance
        //    {
        //        EmployeeId = employeeId,
        //        Date = today,
        //        PunchInTime = DateTime.Now,
        //        Status = "Present"
        //    });
        //    _context.SaveChanges();

        //    TempData["SuccessMessage"] = $"Punched in at {DateTime.Now:HH:mm}";
        //    return RedirectToAction("Index");
        //}
        [HttpPost]
        public IActionResult PunchIn()
        {
            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var today = DateTime.Today;
            var punchInTime = DateTime.Now;

            // Validate dates
            if (today < new DateTime(1753, 1, 1) || today > new DateTime(9999, 12, 31))
            {
                TempData["ErrorMessage"] = "Invalid date for punch-in.";
                return RedirectToAction("Index");
            }
            if (punchInTime < new DateTime(1753, 1, 1) || punchInTime > new DateTime(9999, 12, 31))
            {
                TempData["ErrorMessage"] = "Invalid punch-in time.";
                return RedirectToAction("Index");
            }

            // Force query execution to avoid open DataReader
            var alreadyPunchedIn = _context.Attendances
                .Where(a => a.EmployeeId == employeeId && a.Date.Date == today)
                .ToList()
                .Any();

            if (alreadyPunchedIn)
            {
                TempData["ErrorMessage"] = "You have already punched in today";
                return RedirectToAction("Index");
            }

            _context.Attendances.Add(new Attendance
            {
                EmployeeId = employeeId,
                Date = DateTime.Today,
                PunchInTime = DateTime.Now,
                PunchOutTime = new DateTime(1753, 1, 1), // Safe default or leave to DB default
                Status = "Present"
            });
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"Punched in at {punchInTime:HH:mm}";
            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult PunchOut()
        {
            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            string managerId = _context.Employees.Where(e => e.EmployeeId == employeeId).Select(e => e.ManagerId).FirstOrDefault();
            string employeeName = _context.Employees.Where(e => e.EmployeeId == employeeId).Select(e => e.Name).FirstOrDefault();
            var today = DateTime.Today;

            var attendance = _context.Attendances
                .FirstOrDefault(a => a.EmployeeId == employeeId &&
                                   a.Date.Date == today );

            if (attendance == null)
            {
                TempData["ErrorMessage"] = "You haven't punched in today";
                return RedirectToAction("Index");
            }

            attendance.PunchOutTime = DateTime.Now;
            var duration = attendance.PunchOutTime - attendance.PunchInTime;

            if (duration.TotalHours < 7.5)
            {
                attendance.Status = "Half Day";
                var leaveBalance = _context.LeaveTables.FirstOrDefault(l => l.EmployeeId == employeeId);
                if (leaveBalance != null )
                {
                    leaveBalance.AvailableCasualLeave -= 0.5m;
                    leaveBalance.TotalLeaves -= 0.5m;
                    string lastId = _context.LeaveRequests.OrderByDescending(l => l.LeaveRequestId).Select(l => l.LeaveRequestId).FirstOrDefault();
                    int newNumber = 1;
                    if (!string.IsNullOrEmpty(lastId) && lastId.StartsWith("LR-"))
                    {
                        string numPart = lastId.Substring(3);
                        if (int.TryParse(numPart, out int lastNum))
                        {
                            newNumber = lastNum + 1;
                        }
                    }
                    string newLeaveId = $"LR-{newNumber:D4}";
                    LeaveRequest objLeaveRequest = new LeaveRequest();
                    objLeaveRequest.LeaveRequestId = newLeaveId;
                    objLeaveRequest.EmployeeId = employeeId;
                    objLeaveRequest.StartDate = DateTime.Today;
                    objLeaveRequest.EndDate = DateTime.Today;
                    objLeaveRequest.LeaveType = "Half Day";
                    objLeaveRequest.Reason = "Late PunchIn/PunchOut";
                    objLeaveRequest.ApprovalDate = DateTime.Today;
                    objLeaveRequest.Status = "Approved";
                    objLeaveRequest.ManagerId = managerId;
                    objLeaveRequest.ApprovedById = "System";
                    objLeaveRequest.ApprovalDate= DateTime.Today;   
                    objLeaveRequest.FirstApprovalDate= DateTime.Today;
                    objLeaveRequest.FirstApproverId = "System";
                    objLeaveRequest.SecondApprovalDate=DateTime.Today;
                    objLeaveRequest.SecondApproverId = "System";
                    objLeaveRequest.ManagerComments = "You have made punch in or punched out early please be regular";
                    Notification objNotification=new Notification();
                    string Notification = $"Mr. {employeeName} has punch in late today ,so the 0.5 casual leave has been deducted.There is a kindly request to {employeeName} please be regualr and don't make these mistakes again";
                    string maxNotificationId = _context.Notifications.Max(n => n.NotificationId);
                    string[] parts = null;
                    if (maxNotificationId == null)
                    {
                        maxNotificationId = "NTF-0000";
                    }
                    string nextNotificationId = "";
                    parts = maxNotificationId.Split('-');
                    if (parts.Length == 2 && int.TryParse(parts[1], out int number))
                    {
                        int nextNumber = number + 1;
                        nextNotificationId = $"{parts[0]}-{nextNumber:D4}";
                    }
                    else
                    {
                        nextNotificationId = "NTF-0001";
                    }
                    objNotification.NotificationId = nextNotificationId;
                    objNotification.NotificationText = Notification;
                    objNotification.NotificationVisibleToManager = managerId;
                    objNotification.NotificationVisibleToAdmin1 = "HR001";
                    objNotification.NotificationVisibleToAdmin2 = "EMP006";
                    objNotification.NotificationVisibleToAdmin = "EMP004";
                    objNotification.IsRead = "No";
                    objNotification.IsRead1 = "No";
                    objNotification.IsRead2 = "No";
                    _context.Add(objNotification);
                    _context.Add(objLeaveRequest);
                    TempData["SuccessMessage"] = "Punched out (Half Day) - 0.5 Casual Leave deducted";
                }
            }
            else
            {
                attendance.Status = "Full Day";
                TempData["SuccessMessage"] = "Punched out (Full Day)";
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}