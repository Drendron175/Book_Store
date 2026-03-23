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

        public IActionResult Index()
        {
            // Lấy danh mục (L1, L2, L3...)
            ViewBag.Categories = _context.SanPhams
                .Select(x => x.LoaiSanPham)
                .Distinct()
                .ToList();

            return View(_context.SanPhams.ToList());
        }

        public IActionResult Category(string id)
        {
            if (id.StartsWith("L0"))
            {
                id = "L" + int.Parse(id.Substring(2));
            }

            var data = _context.SanPhams
                .Where(sp => sp.LoaiSanPham == id)
                .ToList();

            return View(data);
        }

        public IActionResult Search(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                return View(new List<SanPham>());
            }

            var result = _context.SanPhams
                .Where(sp => sp.TenSP.ToLower().Contains(keyword.ToLower()))
                .ToList();

            ViewBag.Keyword = keyword;
            return View(result);
        }
    }
}