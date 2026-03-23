using Microsoft.AspNetCore.Mvc;
using Book_Store.Models;
using System.Linq;

namespace Book_Store.Controllers
{
    public class KhoController : Controller
    {
        private readonly BookStoreContext _context;

        public KhoController(BookStoreContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var dsKho = _context.KHO.ToList();
            return View(dsKho);
        }
    }
}