using Microsoft.AspNetCore.Mvc;
using Book_Store.Models;
using System.Linq;

namespace Book_Store.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly BookStoreContext _context;

        public SanPhamController(BookStoreContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var dsSanPham = _context.SanPhams.ToList(); // ✅ đúng tên
            return View(dsSanPham);
        }
    }
}