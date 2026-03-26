using Microsoft.AspNetCore.Mvc;
using Book_Store.Models;
using System.Linq;
using System.Collections.Generic;

namespace Book_Store.Controllers
{
    public class HomeController : Controller
    {
        private readonly BookStoreContext _context;

        public HomeController(BookStoreContext context)
        {
            _context = context;
        }

        // ================== TRANG CHỦ ==================


        // ================== DANH MỤC ==================
        public IActionResult Category(string id)
        {
            var data = _context.SanPhams.ToList();
            return View(data);
        }

        // ================== SEARCH ==================
        public IActionResult Search(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
                return View(new List<SanPham>());

            var result = _context.SanPhams
                .Where(sp => sp.TenSP.ToLower().Contains(keyword.ToLower()))
                .ToList();

            ViewBag.Keyword = keyword;
            return View(result);
        }
        public IActionResult Index()
{
    var list = _context.SanPhams
                .OrderByDescending(x => x.SLSanPham)
                .Take(8)
                .ToList();

    return View(list);
}
    }
}