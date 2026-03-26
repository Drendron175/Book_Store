using Microsoft.AspNetCore.Mvc;
using Book_Store.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace Book_Store.Controllers
{
    public class AccountController : Controller
    {
        private readonly BookStoreContext _context;

        public AccountController(BookStoreContext context)
        {
            _context = context;
        }

        // ===== ĐĂNG NHẬP =====
      // GET: Login
    public IActionResult Login()
    {
        return View();
    }

    // POST: Login
    [HttpPost]
    public IActionResult Login(string email, string password)
    {
        var user = _context.KHACHHANG
            .FirstOrDefault(x => x.Email == email && x.Password == password);

        if (user != null)
        {
            // 🔥 LƯU SESSION
            HttpContext.Session.SetString("UserEmail", user.Email);

            return RedirectToAction("Index", "Home");
        }

        ViewBag.Error = "Sai email hoặc mật khẩu!";
        return View();
    }


        // ===== ĐĂNG KÝ =====
        public IActionResult Register()
        {
            return View();
        }

    [HttpPost]
public IActionResult Register(KHACHHANG kh)
{
    if (ModelState.IsValid)
    {
        // 👇 Tạo mã KH tự động
        kh.MaKH = "KH" + DateTime.Now.Ticks.ToString().Substring(10);

        // 👇 Nếu sợ thiếu thì backup luôn
        if (string.IsNullOrEmpty(kh.SDT))
        {
            kh.SDT = "0000000000";
        }

        _context.KHACHHANG.Add(kh);
        _context.SaveChanges();

        return RedirectToAction("Login");
    }

    ViewBag.Error = "Đăng ký thất bại";
    return View();
}
        // ===== ĐĂNG XUẤT =====
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}