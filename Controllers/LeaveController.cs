//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Samai.Data;
//using Samai.Models;
//using System.Security.Claims;
//using System.Xml.Linq;

//namespace Samai.Controllers
//{
//    [Authorize]
//    public class LeaveController : Controller
//    {
//        private readonly ApplicationDbContext _context;

//        public LeaveController(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        // GET: Leave/Apply
//        public IActionResult Apply()
//        {
//            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);

//            // Applied leaves
//            var appliedLeaves = _context.LeaveRequests
//                .Where(l => l.EmployeeId == employeeId)
//                .OrderByDescending(l => l.RequestDate)
//                .ToList();

//            ViewBag.AppliedLeaves = appliedLeaves;

//            // Fetch leave balance
//            var leaveTable = _context.LeaveTables
//                .FirstOrDefault(lt => lt.EmployeeId == employeeId);

//            var leavesTaken = _context.LeaveRequests
//                .Where(lr => lr.EmployeeId == employeeId && lr.Status == "Approved")
//                .GroupBy(lr => lr.LeaveType)
//                .Select(g => new
//                {
//                    LeaveType = g.Key,
//                    DaysTaken = g.Sum(lr => EF.Functions.DateDiffDay(lr.StartDate, lr.EndDate) + 1)
//                }).ToList();

//            var balanceList = new List<LeaveBalanceRow>();

//            if (leaveTable != null)
//            {
//                balanceList = new List<LeaveBalanceRow>
//                {
//                    new LeaveBalanceRow
//                    {
//                        Type = "Casual",
//                        Total = leaveTable.TotalCasualLeave,
//                        Used = leaveTable.AvailableCasualLeave
//                    },
//                    new LeaveBalanceRow
//                    {
//                        Type = "Sick",
//                        Total = leaveTable.TotalMedicalLeave,
//                        Used = leaveTable.AvailableMedicalLeave
//                    },
//                    new LeaveBalanceRow
//                    {
//                        Type = "Earned",
//                        Total = leaveTable.TotalEarnedLeave,
//                        Used = leaveTable.AvailableEarnedLeave
//                    },
//                    new LeaveBalanceRow
//                    {
//                        Type = "Total",
//                        Total = leaveTable.TotalLeaves,
//                        Used = leaveTable.AvailableLeaves
//                    }
//                };
//            }

//            ViewBag.LeaveBalance = balanceList;

//            return View(new LeaveRequest());
//        }

//        // POST: Leave/Apply
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public IActionResult Apply(string LeaveType, string Reason, DateTime StartDate, DateTime EndDate)
//        {
//            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);

//            // Generate LeaveRequestId
//            string lastId = _context.LeaveRequests.OrderByDescending(l => l.LeaveRequestId).Select(l => l.LeaveRequestId).FirstOrDefault();
//            //List<DateTime> futureLeaveDates = _context.LeaveRequests.Where(l => l.EmployeeId == employeeId && l.EndDate >= DateTime.Today).SelectMany(l => Enumerable.Range(0, (l.EndDate - l.StartDate).Days + 1).Select(offset => l.StartDate.AddDays(offset))).Where(date => date >= DateTime.Today).Distinct().ToList();


//            int newNumber = 1;
//            if (!string.IsNullOrEmpty(lastId) && lastId.StartsWith("LR-"))
//            {
//                string numPart = lastId.Substring(3);
//                if (int.TryParse(numPart, out int lastNum))
//                {
//                    newNumber = lastNum + 1;
//                }
//            }
//            string newLeaveId = $"LR-{newNumber:D4}";

//            // Get ManagerId
//            string managerId = _context.Employees.Where(e => e.EmployeeId == employeeId).Select(e => e.ManagerId).FirstOrDefault();
//            string employeeName = _context.Employees.Where(e => e.EmployeeId == employeeId).Select(e => e.Name).FirstOrDefault();
//            string Notification = $"{employeeName} has applied for {LeaveType} leave with comments: {Reason},Please Approve Or Reject Leave with Comments";
//            string maxNotificationId = _context.Notifications.Max(n => n.NotificationId);
//            string[] parts = null;
//            if (maxNotificationId==null)
//            {
//                maxNotificationId = "NTF-0000";
//            }
//            string nextNotificationId = "";
//            parts = maxNotificationId.Split('-');
//            if (parts.Length == 2 && int.TryParse(parts[1], out int number))
//            {
//                int nextNumber = number + 1;
//                nextNotificationId = $"{parts[0]}-{nextNumber:D4}";
//            }
//            else
//            {
//                nextNotificationId = "NTF-0001";
//            }
//            Notification objNotification= new Notification();
//            objNotification.NotificationId = nextNotificationId;
//            objNotification.NotificationText = Notification;
//            objNotification.NotificationVisibleToManager = managerId;
//            objNotification.NotificationVisibleToAdmin = "HR001";
//            objNotification.NotificationVisibleToAdmin = "EMP005";
//            objNotification.NotificationVisibleToAdmin1 = "EMP007";
//            objNotification.NotificationVisibleToAdmin2 = "EMP006";
//            objNotification.IsRead = "No";
//            objNotification.IsRead1 = "No";
//            objNotification.IsRead2 = "No";
//            _context.Notifications.Add(objNotification);

//            var leaveRequest = new LeaveRequest
//            {
//                LeaveRequestId = newLeaveId,
//                EmployeeId = employeeId,
//                StartDate = StartDate,
//                EndDate = EndDate,
//                LeaveType = LeaveType,
//                Reason = Reason,
//                RequestDate = DateTime.Now,
//                Status = "Pending",
//                ApprovedById = null,
//                FirstApproverId = "Not Needed",
//                FirstApprovalDate = null,
//                SecondApproverId = "Not Needed",
//                SecondApprovalDate = null,
//                ManagerId = managerId,
//                ManagerComments = ""
//            };

//            _context.LeaveRequests.Add(leaveRequest);
//            _context.SaveChanges();

//            TempData["SuccessMessage"] = "Leave applied successfully!";
//            return RedirectToAction("Apply");
//        }
//    }

//    // Support model
//    public class LeaveBalanceRow
//    {
//        public string Type { get; set; }
//        public decimal Total { get; set; }
//        public decimal Used { get; set; }
//        public decimal Available => Total - Used;
//    }
//}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Samai.Data;
using Samai.Models;
using System.Security.Claims;
using System.Linq;
using System.Threading.Tasks;

namespace Samai.Controllers
{
    [Authorize]
    public class LeaveController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LeaveController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Leave/Apply
        public async Task<IActionResult> Apply()
        {
            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Get configuration values from SystemConfigurations table
            var leaveTypes = await SystemConfigurations.GetConfigItemsAsync(_context, "LeaveTypes");
            var reasons = await SystemConfigurations.GetConfigItemsAsync(_context, "LeaveReason");

            ViewBag.LeaveTypes = leaveTypes;
            ViewBag.Reasons = reasons;

            // Applied leaves
            var appliedLeaves = await _context.LeaveRequests
                .Where(l => l.EmployeeId == employeeId)
                .OrderByDescending(l => l.RequestDate)
                .ToListAsync();

            ViewBag.AppliedLeaves = appliedLeaves;

            // Fetch leave balance
            var leaveTable = await _context.LeaveTables
                .FirstOrDefaultAsync(lt => lt.EmployeeId == employeeId);

            var balanceList = new List<LeaveBalanceRow>();

            if (leaveTable != null)
            {
                balanceList = new List<LeaveBalanceRow>
                {
                    new LeaveBalanceRow
                    {
                        Type = "Casual",
                        Total = leaveTable.TotalCasualLeave,
                        Used = leaveTable.TotalCasualLeave - leaveTable.AvailableCasualLeave
                    },
                    new LeaveBalanceRow
                    {
                        Type = "Sick",
                        Total = leaveTable.TotalMedicalLeave,
                        Used = leaveTable.TotalMedicalLeave - leaveTable.AvailableMedicalLeave
                    },
                    new LeaveBalanceRow
                    {
                        Type = "Earned",
                        Total = leaveTable.TotalEarnedLeave,
                        Used = leaveTable.TotalEarnedLeave - leaveTable.AvailableEarnedLeave
                    },
                    new LeaveBalanceRow
                    {
                        Type = "Total",
                        Total = leaveTable.TotalLeaves,
                        Used = leaveTable.TotalLeaves - leaveTable.AvailableLeaves
                    }
                };
            }

            ViewBag.LeaveBalance = balanceList;

            return View(new LeaveRequest());
        }

        // POST: Leave/Apply
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(LeaveRequest model)
        {
            if (!ModelState.IsValid)
            {
                // Reload configuration values if model is invalid
                ViewBag.LeaveTypes = await SystemConfigurations.GetConfigItemsAsync(_context, "LeaveTypes");
                ViewBag.Reasons = await SystemConfigurations.GetConfigItemsAsync(_context, "LeaveReason");
                return View(model);
            }

            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Generate LeaveRequestId
            string lastId = await _context.LeaveRequests
                .OrderByDescending(l => l.LeaveRequestId)
                .Select(l => l.LeaveRequestId)
                .FirstOrDefaultAsync();

            int newNumber = 1;
            if (!string.IsNullOrEmpty(lastId) && lastId.StartsWith("LR-"))
            {
                if (int.TryParse(lastId.Substring(3), out int lastNum))
                {
                    newNumber = lastNum + 1;
                }
            }
            string newLeaveId = $"LR-{newNumber:D4}";

            // Get ManagerId and EmployeeName
            var employee = await _context.Employees
                .Where(e => e.EmployeeId == employeeId)
                .Select(e => new { e.ManagerId, e.Name })
                .FirstOrDefaultAsync();

            if (employee == null)
            {
                TempData["ErrorMessage"] = "Employee record not found!";
                return RedirectToAction("Apply");
            }

            // Create notification
            string notificationText = $"{employee.Name} has applied for {model.LeaveType} leave with comments: {model.Reason}, Please Approve Or Reject Leave with Comments";

            string maxNotificationId = await _context.Notifications
                .MaxAsync(n => (string?)n.NotificationId) ?? "NTF-0000";

            string nextNotificationId = GenerateNextId(maxNotificationId, "NTF");

            var notification = new Notification
            {
                NotificationId = nextNotificationId,
                NotificationText = notificationText,
                NotificationVisibleToManager = employee.ManagerId,
                NotificationVisibleToAdmin = "HR001",
                IsRead = "No"
            };

            var leaveRequest = new LeaveRequest
            {
                LeaveRequestId = newLeaveId,
                EmployeeId = employeeId,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                LeaveType = model.LeaveType,
                Reason = model.Reason,
                RequestDate = DateTime.Now,
                Status = "Pending",
                ManagerId = employee.ManagerId
            };

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Notifications.Add(notification);
                _context.LeaveRequests.Add(leaveRequest);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Leave applied successfully!";
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["ErrorMessage"] = "Failed to apply leave. Please try again.";
            }

            return RedirectToAction("Apply");
        }

        private string GenerateNextId(string currentId, string prefix)
        {
            if (string.IsNullOrEmpty(currentId))
            {
                return $"{prefix}-0001";
            }

            var parts = currentId.Split('-');
            if (parts.Length == 2 && int.TryParse(parts[1], out int number))
            {
                return $"{parts[0]}-{number + 1:D4}";
            }

            return $"{prefix}-0001";
        }
    }

    public class LeaveBalanceRow
    {
        public string Type { get; set; }
        public decimal Total { get; set; }
        public decimal Used { get; set; }
        public decimal Available => Total - Used;
    }
}