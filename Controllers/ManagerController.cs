using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RoleBasedLeaveManagement.Models;
using RoleBasedLeaveManagement.Services;

namespace RoleBasedLeaveManagement.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ManagerController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly ILeaveService _leaveService;

        public ManagerController(UserManager<User> userManager, ILeaveService leaveService)
        {
            _userManager = userManager;
            _leaveService = leaveService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var teamRequests = await _leaveService.GetTeamLeaveRequests(user.Id);
            return View(teamRequests);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveRequest(int id, string comments)
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _leaveService.UpdateLeaveStatus(id, LeaveStatus.Approved, user.Id, comments);

            if (result)
                return RedirectToAction("Index");
            else
                return View("Error");
        }

        [HttpPost]
        public async Task<IActionResult> RejectRequest(int id, string comments)
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _leaveService.UpdateLeaveStatus(id, LeaveStatus.Rejected, user.Id, comments);

            if (result)
                return RedirectToAction("Index");
            else
                return View("Error");
        }
    }
}
