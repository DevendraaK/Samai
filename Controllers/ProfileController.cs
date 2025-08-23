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

        public IActionResult Edit()
        {
            var employees = _context.Employees
                .Select(e => new { e.EmployeeId, e.Name })
                .ToList();

            ViewBag.EmployeeList = employees;
            return View();
        }

        [HttpGet]
        public IActionResult GetEmployeeData(string employeeId)
        {
            var employee = _context.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);

            if (employee == null)
            {
                return NotFound();
            }

            return Json(new
            {
                employeeId = employee.EmployeeId,
                name = employee.Name,
                email = employee.Email,
                currentPosition = employee.CurrentPosition,
                dateofJoining = employee.DateofJoining.ToString("yyyy-MM-dd"),
                contactNumber = employee.ContactNumber,
                otherContactNumber = employee.OtherContactNumber,
                relationAssociatedWithContactNumber = employee.RelationAssociatedWithContactNumber,
                address = employee.Address,
                bankName = employee.BankName,
                bankAccountNumber = employee.BankAccountNumber,
                managerName = employee.ManagerName,
                projectName = employee.ProjectName,
                teamName = employee.TeamName,
                currentCTC = employee.CurrentCTC,
                aadharNumber = employee.AadharNumber,
                panNumber = employee.PanNumber,
                uanNumber = employee.UANNumber
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditEmployee(Employee model, string password)
        {
            // Validate password (you can customize this validation)
            if (password != "admin123") // Replace with your actual password validation
            {
                TempData["ErrorMessage"] = "Invalid password!";
                return RedirectToAction("Edit");
            }

            var employee = _context.Employees.FirstOrDefault(e => e.EmployeeId == model.EmployeeId);

            if (employee == null)
            {
                return NotFound();
            }

            // Update all editable fields
            employee.Name = model.Name;
            employee.CurrentPosition = model.CurrentPosition;
            employee.ContactNumber = model.ContactNumber;
            employee.OtherContactNumber = model.OtherContactNumber;
            employee.RelationAssociatedWithContactNumber = model.RelationAssociatedWithContactNumber;
            employee.Address = model.Address;
            employee.BankName = model.BankName;
            employee.BankAccountNumber = model.BankAccountNumber;
            employee.ManagerName = model.ManagerName;
            employee.ProjectName = model.ProjectName;
            employee.TeamName = model.TeamName;
            employee.CurrentCTC = model.CurrentCTC;

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Employee profile updated successfully!";
            return RedirectToAction("Edit");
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
