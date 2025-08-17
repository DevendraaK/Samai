using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Samai.Data;
using Samai.Models;
using Samai.ViewModels;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Samai.Controllers
{
    [Authorize(Roles = "Manager,Admin")]
    public class ManageController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ManageController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Manage
        public async Task<IActionResult> Index()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var leaveRequests = await _context.LeaveRequests
                .Include(l => l.Employee)
                .Where(l => l.ManagerId == currentUserId)
                .Select(l => new LeaveRequestViewModel
                {
                    LeaveRequestId = l.LeaveRequestId,
                    EmployeeId = l.EmployeeId,
                    EmployeeName = l.Employee.Name,
                    LeaveType = l.LeaveType,
                    Status = l.Status,
                    StartDate = l.StartDate,
                    EndDate = l.EndDate,
                    Reason = l.Reason,
                    RequestDate = l.RequestDate
                })
                .ToListAsync();

            if (leaveRequests.Count == 0)
            {
                leaveRequests = await _context.LeaveRequests
                    .Include(l => l.Employee)
                    .Where(l => l.ManagerId == "Admin")
                    .Select(l => new LeaveRequestViewModel
                    {
                        LeaveRequestId = l.LeaveRequestId,
                        EmployeeId = l.EmployeeId,
                        EmployeeName = l.Employee.Name,
                        LeaveType = l.LeaveType,
                        Status = l.Status,
                        StartDate = l.StartDate,
                        EndDate = l.EndDate,
                        Reason = l.Reason,
                        RequestDate = l.RequestDate
                    })
                    .ToListAsync();
            }

            return View("Manage", leaveRequests);
        }

        // POST: /Manage/HandleAction
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HandleAction(string leaveRequestId, string actionType, string comment)
        {
            var leave = await _context.LeaveRequests.FirstOrDefaultAsync(l => l.LeaveRequestId == leaveRequestId);
            var approverId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (leave != null && leave.Status == "Pending")
            {
                leave.FirstApproverId = approverId;
                leave.FirstApprovalDate = DateTime.Now;
                leave.SecondApproverId = approverId;
                leave.SecondApprovalDate = DateTime.Now;

                if (actionType == "Approve")
                {
                    leave.Status = "Approved";
                    leave.ApprovedById = approverId;
                    leave.ApprovalDate = DateTime.Now;

                    var objLeaveTable = await _context.LeaveTables.FirstOrDefaultAsync(l => l.EmployeeId == leave.EmployeeId);
                    if (objLeaveTable != null)
                    {
                        if (leave.LeaveType == "Casual")
                        {
                            objLeaveTable.AvailableCasualLeave -= 1;
                            objLeaveTable.AvailableLeaves -= 1;
                        }
                        else if (leave.LeaveType == "Sick")
                        {
                            objLeaveTable.AvailableMedicalLeave -= 1;
                            objLeaveTable.AvailableLeaves -= 1;
                        }
                        else if (leave.LeaveType == "Earned")
                        {
                            objLeaveTable.AvailableEarnedLeave -= 1;
                            objLeaveTable.AvailableLeaves -= 1;
                        }
                        else if (leave.LeaveType == "Paternity")
                        {
                            objLeaveTable.TotalLeaves += 15;
                        }
                        else
                        {
                            objLeaveTable.AvailableLeaves += 60;
                        }

                        _context.LeaveTables.Update(objLeaveTable);
                    }
                }
                else if (actionType == "Reject")
                {
                    leave.Status = "Rejected";
                }

                // Store comment if your model has a Comment property
                // leave.Comment = comment;

                _context.LeaveRequests.Update(leave);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
