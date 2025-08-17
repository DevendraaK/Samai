using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Samai.Data;
using Samai.Models;
using System.Security.Claims;

namespace Samai.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var employee = _context.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(Employee model)
        {
            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var employee = _context.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);

            if (employee == null)
            {
                return NotFound();
            }

            // Only allow updating specific fields
            employee.ContactNumber = model.ContactNumber;
            employee.OtherContactNumber = model.OtherContactNumber;
            employee.RelationAssociatedWithContactNumber = model.RelationAssociatedWithContactNumber;
            employee.Address = model.Address;
            employee.BankName = model.BankName;
            employee.BankAccountNumber = model.BankAccountNumber;

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Profile updated successfully!";
            return RedirectToAction("Index");
        }
    }
}