using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RoleBasedLeaveManagement.Models;
using RoleBasedLeaveManagement.Services;

namespace RoleBasedLeaveManagement.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly ILeaveService _leaveService;

        public EmployeeController(UserManager<User> userManager, ILeaveService leaveService)
        {
            _userManager = userManager;
            _leaveService = leaveService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var leaveRequests = await _leaveService.GetUserLeaveRequests(user.Id);
            return View(leaveRequests);
        }

        [HttpGet]
        public IActionResult RequestLeave()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RequestLeave(LeaveRequest model)
        {
           // if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                model.UserId = user.Id;
                model.Status = LeaveStatus.Pending;
                model.Comments = "Test";
                //model.ReviewedById = "Manager";
                model.ReviewedDate = Convert.ToDateTime(DateTime.Now);
               
                var result = await _leaveService.CreateLeaveRequest(model);

                if (result)
                    return RedirectToAction("Index");
                else
                    ModelState.AddModelError("", "Error creating leave request");
            }

            return View(model);
        }
    }
}
