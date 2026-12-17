using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace LabTask_everyday.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Username = User.Identity?.Name;
            ViewBag.IsAdmin = User.IsInRole("Admin");
            ViewBag.IsManager = User.IsInRole("Manager");
            ViewBag.IsUser = User.IsInRole("User");
            return View();
        }

        [Authorize(Roles = "Admin")]
        public IActionResult AdminOnly()
        {
            return View();
        }
        // GET: /Dashboard/Management (Accessible to Admin OR Manager)
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Management()
        {
            return Content(" This is management page");
        }

    }
}
