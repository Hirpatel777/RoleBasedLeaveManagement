using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleBasedLeaveManagement.Services;

namespace RoleBasedLeaveManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ILeaveService _leaveService;

        public AdminController(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        public async Task<IActionResult> Index()
        {
            var analytics = await _leaveService.GetAnalytics();
            return View(analytics);
        }
    }
}
