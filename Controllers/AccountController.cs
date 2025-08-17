using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Samai.Data;
using Samai.Models;
using System.Security.Claims;

namespace Samai.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AccountController> _logger;

        public AccountController(ApplicationDbContext context, ILogger<AccountController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                TempData["ErrorMessage"] = "Email and Password cannot be empty";
                return View();
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == email && e.Password == password);

            if (employee == null)
            {
                TempData["ErrorMessage"] = "Invalid login credentials";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, employee.EmployeeId),
                new Claim(ClaimTypes.Name, employee.Name),
                new Claim(ClaimTypes.Email, employee.Email),
                new Claim(ClaimTypes.Role, employee.Role)
            };
            DateTime jobDate = DateTime.Today; // ya jo bhi date check karni hai

            string hasJobExecuted = _context.AttedanceJobs.Where(o => o.JobDate == DateTime.Today).Select(o => o.HasJobExecuted).FirstOrDefault(); // yeh property ka naam hona chahiye.FirstOrDefault();

            if (employee.Role == "Admin" && hasJobExecuted!="Yes")
            {
                await RunAdminJobAsync();
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            HttpContext.Session.SetString("EmployeeId", employee.EmployeeId);

            _logger.LogInformation($"User {employee} logged in successfully");
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            _logger.LogInformation("User logged out");
            return RedirectToAction("Login", "Account");
        }
        private async Task RunAdminJobAsync()
        {
            await HalfDayApproveJob();
            AttedanceJob objAttendanceJob = new AttedanceJob();
            Attendance objAttendance = new Attendance();
            DateTime oneDayBefore = DateTime.Now.AddDays(-1).Date;
            var approverId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int nextNumber = 0;
            Holiday objHoliDay=new Holiday();
            bool isWeekend = oneDayBefore.DayOfWeek == DayOfWeek.Saturday || oneDayBefore.DayOfWeek == DayOfWeek.Sunday;

            // Holiday check
            bool isHoliday = await _context.Holidays.AnyAsync(h => h.HolidayDate.Date == oneDayBefore);

            // Saturday ya Sunday check karo
            if (!isWeekend && !isHoliday)
            {
                List<Employee> employees = await _context.Employees.ToListAsync();

                List<string> attendanceEmployeeIds = await _context.Attendances.Where(a => a.Date.Date == oneDayBefore).Select(a => a.EmployeeId).ToListAsync();

                List<Employee> absentEmployees = employees.Where(e => !attendanceEmployeeIds.Contains(e.EmployeeId)).ToList();

                foreach (Employee emp in absentEmployees)
                {
                    var leaveInfo = _context.LeaveRequests.Where(l => l.EmployeeId == emp.EmployeeId && l.StartDate <= DateTime.Today && l.EndDate >= DateTime.Today).Select(l => new { l.LeaveType, l.Status,l.LeaveRequestId }).FirstOrDefault();
                    if (leaveInfo == null)
                    {
                        objAttendance = new Attendance(); // 
                        objAttendance.EmployeeId = emp.EmployeeId;
                        objAttendance.Date = oneDayBefore;
                        objAttendance.PunchInTime = DateTime.Now;
                        objAttendance.PunchOutTime = DateTime.Now;
                        objAttendance.Status = "Absent";
                        _context.Attendances.Add(objAttendance);
                    }
                    else
                    {

                        bool isOnLeaveToday = leaveInfo != null;

                        string leaveType = leaveInfo?.LeaveType ?? "";
                        string leaveStatus = leaveInfo?.Status ?? "";
                        string leaveRequestId = leaveInfo?.LeaveRequestId ?? "";
                        objAttendance = new Attendance(); 
                        objAttendance.EmployeeId = emp.EmployeeId;
                        objAttendance.Date = oneDayBefore;
                        objAttendance.PunchInTime = DateTime.Now;
                        objAttendance.PunchOutTime = DateTime.Now;
                        objAttendance.Status = leaveStatus;
                        _context.Attendances.Add(objAttendance);
                        var leave = await _context.LeaveRequests.FirstOrDefaultAsync(l => l.LeaveRequestId == leaveRequestId);
                        if (leave.LeaveType=="Sick" && leave.Status=="Pending")
                        {
                            leave.Status = "Approved";
                            leave.ApprovedById = approverId;
                            leave.ApprovalDate = DateTime.Now;

                            var objLeaveTable = await _context.LeaveTables.FirstOrDefaultAsync(l => l.EmployeeId == leave.EmployeeId);
                            if (objLeaveTable != null)
                            {
                                if (leave.LeaveType == "Sick")
                                {
                                    objLeaveTable.AvailableMedicalLeave -= 1;
                                    objLeaveTable.AvailableLeaves -= 1;
                                }
                                _context.LeaveTables.Update(objLeaveTable);
                            }
                            string appliedPersonid = emp.EmployeeId;
                            string appliedPerson=_context.Employees.Where(e=>e.EmployeeId== appliedPersonid).Select(e=>e.Name).FirstOrDefault();
                            string managerId= _context.Employees.Where(e => e.EmployeeId == appliedPersonid).Select(e => e.ManagerId).FirstOrDefault();
                            string employeeName = _context.Employees.Where(e => e.EmployeeId == employeeId).Select(e => e.Name).FirstOrDefault();
                            string Notification = $"{appliedPerson}, your sick leave has been approved by our team. We wish you a speedy recovery.";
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
                                nextNotificationId = $"{parts[0]}-{number+1:D4}";
                            }
                            else
                            {
                                nextNotificationId = "NTF-0001";
                            }
                            Notification objNotification = new Notification();
                            objNotification.NotificationId = nextNotificationId;
                            objNotification.NotificationText = Notification;
                            objNotification.NotificationVisibleToManager = managerId;
                            string HrId = await SystemConfigurations.GetConfigValueAsync(_context, "HRID");
                            objNotification.NotificationVisibleToAdmin = "HR001";
                            objNotification.NotificationVisibleToAdmin = "EMP005";
                            objNotification.NotificationVisibleToAdmin1 = "EMP007";
                            objNotification.NotificationVisibleToAdmin2 = "EMP006";
                            objNotification.IsRead = "No";
                            objNotification.IsRead1 = "No";
                            objNotification.IsRead2 = "No";
                            _context.Notifications.Add(objNotification);

                        }


                    }


                }
                //string maxJobId = _context.AttedanceJobs.Max(o => o.JobId);
                //int currentNumber = int.Parse(maxJobId.Split('-')[1]);
                //nextNumber = currentNumber + 1;
                //string newJobId = "Job-" + nextNumber.ToString("D4");
                //objAttendanceJob.JobId = newJobId;
                //objAttendanceJob.HasJobExecuted = "Yes";
                //objAttendanceJob.JobDate = DateTime.Today;
                //_context.AttedanceJobs.Add(objAttendanceJob);


            }
            else
            {
                _logger.LogInformation(oneDayBefore.ToString("dddd") + " ko attendance check skip kiya gaya.");
            }
            string maxJobId = _context.AttedanceJobs.Max(o => o.JobId);
            int currentNumber = int.Parse(maxJobId.Split('-')[1]);
            nextNumber = currentNumber + 1;
            string newJobId = "Job-" + nextNumber.ToString("D4");
            objAttendanceJob.JobId = newJobId;
            objAttendanceJob.HasJobExecuted = "Yes";
            objAttendanceJob.JobDate = DateTime.Today;
            _context.AttedanceJobs.Add(objAttendanceJob);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin-specific background job executed successfully.");
        }
        private async Task HalfDayApproveJob()
        {
            try
            {
                // Get yesterday's date (at midnight)
                DateTime oneDayBefore = DateTime.Now.AddDays(-1).Date;

                // Get all employees who were present yesterday
                var presentEmployees = await _context.Attendances
                    .Where(a => a.Date.Date == oneDayBefore && a.Status == "Present")
                    .Select(a => a.EmployeeId)
                    .Distinct()
                    .ToListAsync();

                // Get all leave records for these employees in one query
                var leaveRecords = await _context.LeaveTables
                    .Where(l => presentEmployees.Contains(l.EmployeeId))
                    .ToListAsync();

                foreach (var leaveRecord in leaveRecords)
                {
                    // Deduct half-day leave
                    leaveRecord.AvailableCasualLeave -= 0.5m;
                    leaveRecord.TotalLeaves -= 0.5m;

                    // Ensure values don't go negative
                    if (leaveRecord.AvailableCasualLeave < 0)
                        leaveRecord.AvailableCasualLeave = 0;
                    if (leaveRecord.TotalLeaves < 0)
                        leaveRecord.TotalLeaves = 0;
                }

                // Save all changes to database
                int recordsUpdated = await _context.SaveChangesAsync();

                // Optional: Log how many records were updated
                Console.WriteLine($"Updated {recordsUpdated} leave records for half-day deduction.");
            }
            catch (Exception ex)
            {
                // Log the error properly in your application
                Console.WriteLine($"Error in HalfDayApproveJob: {ex.Message}");
                throw; // Re-throw if you want calling code to handle
            }
        }


    }
}