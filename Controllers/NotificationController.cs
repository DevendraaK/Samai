using Microsoft.AspNetCore.Mvc;
using Samai.Data;
using Samai.Models;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
namespace Samai.Controllers
{
    public class NotificationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NotificationController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.IsInRole("Manager") ? "Manager"
                                 : User.IsInRole("Admin") ? "Admin"
                                 : User.IsInRole("Admin1") ? "Admin1"
                                 : User.IsInRole("Admin2") ? "Admin2"
                                 : null;

            var notifications = _context.Notifications.ToList();

            var filteredNotifications = new List<Notification>();

            foreach (var notification in notifications)
            {
                if (currentUserRole == "Manager" && notification.NotificationVisibleToManager == currentUserId)
                    filteredNotifications.Add(notification);
                else if (currentUserRole == "Admin" && notification.NotificationVisibleToAdmin == "true")
                    filteredNotifications.Add(notification);
                else if(currentUserRole=="Admin")
                {
                    filteredNotifications.Add(notification);
                }
                else if (currentUserId==notification.NotificationVisibleToAdmin1)
                {
                    filteredNotifications.Add(notification);
                }
            }

            return View(filteredNotifications);
        }

        [HttpPost]
        public IActionResult MarkAsRead(string id)
        {
            var notification = _context.Notifications.FirstOrDefault(n => n.NotificationId == id);
            if (notification == null) return NotFound();

            var role = User.IsInRole("Manager") ? "Manager"
                      : User.IsInRole("Admin") ? "Admin"
                      : User.IsInRole("Admin1") ? "Admin1"
                      : User.IsInRole("Admin2") ? "Admin2"
                      : null;

            if (role == "Manager") notification.IsRead = "true";
            else if (role == "Admin") notification.IsRead1 = "true";

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
