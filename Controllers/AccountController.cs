using Microsoft.AspNetCore.Mvc;
using Book_Store.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace Book_Store.Controllers
{
    public class AccountController : Controller
    {
        private readonly BookStoreContext _context;

        public AccountController(BookStoreContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string sdt)
        {
            var normalizedPhone = NormalizePhone(sdt);

            if (string.IsNullOrWhiteSpace(normalizedPhone))
            {
                ViewBag.Error = "Vui long nhap so dien thoai.";
                return View();
            }

            var user = _context.KHACHHANG
                .AsEnumerable()
                .FirstOrDefault(x => NormalizePhone(x.SDT) == normalizedPhone);

            if (user == null)
            {
                ViewBag.Error = "Khong tim thay khach hang voi so dien thoai nay.";
                return View();
            }

            HttpContext.Session.SetString("UserEmail", user.HoTen);
            HttpContext.Session.SetString("UserPhone", user.SDT);
            HttpContext.Session.SetString("UserId", user.MaKH);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(KHACHHANG kh)
        {
            ModelState.Remove(nameof(KHACHHANG.Email));
            ModelState.Remove(nameof(KHACHHANG.Password));

            if (ModelState.IsValid)
            {
                kh.MaKH = "KH" + DateTime.Now.Ticks.ToString().Substring(10);

                if (string.IsNullOrWhiteSpace(kh.SDT))
                {
                    kh.SDT = "0000000000";
                }

                kh.Email = string.Empty;
                kh.Password = string.Empty;

                _context.KHACHHANG.Add(kh);
                _context.SaveChanges();

                TempData["Success"] = "Dang ky khach hang thanh cong.";
                return RedirectToAction("Login");
            }

            ViewBag.Error = "Dang ky that bai. Vui long kiem tra lai thong tin.";
            return View(kh);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        private static string NormalizePhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return string.Empty;
            }

            return new string(phone.Where(char.IsDigit).ToArray());
        }
    }
}
