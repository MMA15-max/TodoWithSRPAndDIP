using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoWithSRPAndDIP.Filters;

namespace TodoWithSRPAndDIP.Controllers
{
    [ThemeFilter]   // injecte le thème pour toutes les actions
    [LoggingFilter] // journalise toutes les actions
    public class AccountController : Controller
    {
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "admin" && password == "admin123")
            {
                HttpContext.Session.SetString("UserLogin", username);
                return RedirectToAction("Index", "Todos");
            }
            ViewBag.Error = "Identifiants incorrects";
            return View();
        }

        [HttpPost]
        public IActionResult SetTheme(string theme)
        {
            Response.Cookies.Append("Theme", theme, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(30),
                HttpOnly = false
            });

            return Redirect(Request.Headers["Referer"].ToString());
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UserLogin");
            return RedirectToAction("Login");
        }
    }
}
