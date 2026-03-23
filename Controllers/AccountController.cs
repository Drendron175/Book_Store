using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace Book_Store.Controllers
{
    public class AccountController : Controller
    {
        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            // 👉 TẠM THỜI hardcode (chưa nối DB)
            if (email == "admin@gmail.com" && password == "123")
            {
                HttpContext.Session.SetString("User", email);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
            return View();
        }

        // LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}