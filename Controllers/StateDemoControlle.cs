using Microsoft.AspNetCore.Mvc;

namespace LabTask_everyday.Controllers
{
    public class StateDemoControlle : Controller
    {
        // GET: /StateDemo/Index
        public IActionResult Index()
        {
            // Read Session
            ViewBag.SessionUser = HttpContext.Session.GetString("DemoUser") ?? "Not Set";
            ViewBag.SessionCounter = HttpContext.Session.GetInt32("VisitCount") ?? 0;
            // Read Cookie
            ViewBag.ThemeCookie = Request.Cookies["UserTheme"] ?? "Default (Light)";
            return View();
        }
        [HttpPost]
        public IActionResult SetSessionData(string username)
        {
            HttpContext.Session.SetString("DemoUser", username ?? "Guest");
            int count = (HttpContext.Session.GetInt32("VisitCount") ?? 0) + 1;
            HttpContext.Session.SetInt32("VisitCount", count);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult SetThemeCookie(string theme)
        {
            var cookieOptions = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(7),
                HttpOnly = true,
                IsEssential = true
            };
            Response.Cookies.Append("UserTheme", theme, cookieOptions);
            return RedirectToAction("Index");
        }
        public IActionResult ClearState()
        {
            HttpContext.Session.Clear();
            Response.Cookies.Delete("UserTheme");
            return RedirectToAction("Index");

        }
    }
}
