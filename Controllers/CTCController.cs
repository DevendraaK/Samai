using Microsoft.AspNetCore.Mvc;
using Samai.Data;
using Samai.Models;
using System;
using System.Linq;
using System.Security.Claims;


namespace Samai.Controllers
{
    public class CTCController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CTCController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var ctcList = _context.CTCS.OrderByDescending(c => c.CTCID).ToList();
            return View(ctcList);
        }

        [HttpPost]
        public IActionResult UpdateHike(string ctcId, decimal hikePercentage)
        {
            string employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            CTC ctc = _context.CTCS.FirstOrDefault(c => c.CTCID == ctcId);
            string maxctcid = _context.CTCS.Max(c => c.CTCID);
            string[] parts = maxctcid.Split('-');
            string nextCtcId = "";
            if (parts.Length == 2 && int.TryParse(parts[1], out int currentNumber))
            {
                int nextNumber = currentNumber + 1;
                nextCtcId = $"CTC-{nextNumber:D4}"; // Format with leading zeros
            }
            if (ctc == null) return NotFound();

            ctc.HikePercentage = hikePercentage;
            Notification objNotification = new Notification();
            string managerId = _context.Employees.Where(e => e.EmployeeId == employeeId).Select(e => e.ManagerId).FirstOrDefault();
            string employeeName = _context.Employees.Where(e => e.EmployeeId == employeeId).Select(e => e.Name).FirstOrDefault();
            string Notification = $"{employeeName} has given hike of {hikePercentage} ,Congratulations {employeeName}";
            string maxNotificationId = _context.Notifications.Max(n => n.NotificationId);
            string[] part = null;
            if (maxNotificationId == null)
            {
                maxNotificationId = "NTF-0000";
            }
            string nextNotificationId = "";
            part = maxNotificationId.Split('-');
            if (part.Length == 2 && int.TryParse(part[1], out int number))
            {
                int nextNumber = number + 1;
                nextNotificationId = $"{part[0]}-{nextNumber:D4}";
            }
            objNotification.NotificationId = nextNotificationId;
            objNotification.NotificationText = Notification;
            objNotification.NotificationVisibleToManager = managerId;
            objNotification.NotificationVisibleToAdmin1 = employeeId;
            objNotification.NotificationVisibleToAdmin2 = employeeId;
            objNotification.NotificationVisibleToAdmin = employeeId;
            objNotification.IsRead = "No";
            objNotification.IsRead1 = "No";
            objNotification.IsRead2 = "No";
            ctc.PrevSalary = ctc.MonthlyCTC;
            ctc.CTCID = nextCtcId;
            ctc.MonthlyCTC = ctc.MonthlyCTC + (ctc.MonthlyCTC * hikePercentage / 100);
            ctc.YealyCtc = ctc.MonthlyCTC * 12;
            ctc.InhandSalary = ctc.MonthlyCTC * 0.75M;
            ctc.UpdateBy = User.Identity.Name ?? "System";
            ctc.UpdatedOn = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            _context.Add(ctc);
            _context.Add(objNotification);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
