using Microsoft.AspNetCore.Mvc;
using Book_Store.Models;
using System.Collections.Generic;
using System.Linq;

namespace Book_Store.Controllers
{
    public class CartController : Controller
    {
        private readonly BookStoreContext _context;

        public CartController(BookStoreContext context)
        {
            _context = context;
        }

        // 🧠 Lấy giỏ hàng từ Session
        private List<CartItem> GetCart()
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>("Cart");

            if (cart == null)
            {
                cart = new List<CartItem>();
                HttpContext.Session.SetObject("Cart", cart);
            }

            return cart;
        }

        // 🛒 Thêm sản phẩm vào giỏ
        public IActionResult AddToCart(string id)
{
    var cart = GetCart();

    var sp = _context.SanPhams.FirstOrDefault(x => x.MaSP == id);

    if (sp != null)
    {
        var item = cart.FirstOrDefault(x => x.SanPham.MaSP == id);

        if (item == null)
        {
            cart.Add(new CartItem
            {
                SanPham = sp,
                SoLuong = 1
            });
        }
        else
        {
            item.SoLuong++;
        }
    }

    HttpContext.Session.SetObject("Cart", cart);

    return Ok(); // 🔥 QUAN TRỌNG
}

        // 📄 Hiển thị giỏ hàng
        public IActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        // ❌ Xóa sản phẩm khỏi giỏ
        public IActionResult Remove(string id)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.SanPham.MaSP == id);

            if (item != null)
            {
                cart.Remove(item);
            }

            HttpContext.Session.SetObject("Cart", cart);

            return RedirectToAction("Index");
        }

        // ➕ Tăng số lượng
        public IActionResult Increase(string id)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.SanPham.MaSP == id);

            if (item != null)
            {
                item.SoLuong++;
            }

            HttpContext.Session.SetObject("Cart", cart);

            return RedirectToAction("Index");
        }

        // ➖ Giảm số lượng
        public IActionResult Decrease(string id)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.SanPham.MaSP == id);

            if (item != null)
            {
                item.SoLuong--;

                if (item.SoLuong <= 0)
                {
                    cart.Remove(item);
                }
            }

            HttpContext.Session.SetObject("Cart", cart);

            return RedirectToAction("Index");
        }
      public IActionResult Checkout()
{
    var cart = GetCart();

    if (cart == null || cart.Count == 0)
    {
        return RedirectToAction("Index");
    }

    string maDH = "DH" + DateTime.Now.Ticks;

    // 🧾 1. LƯU ĐƠN HÀNG TRƯỚC
    var donhang = new DONHANG
    {
        MaDonHang = maDH,
        NgayLap = DateTime.Now,
        TongTien = cart.Sum(x => x.SoLuong * x.SanPham.Gia),
        MaKH = "KH1",
        MaNV = "NV1",
        MaKM = "KM1"
    };

    _context.DONHANG.Add(donhang);
    _context.SaveChanges(); // 🔥 QUAN TRỌNG (phải có dòng này)

    // 🧾 2. LƯU CHI TIẾT
    foreach (var item in cart)
    {
        var ct = new CHITIETDONHANG
        {
            MaDonHang = maDH,
            MaSP = item.SanPham.MaSP,
            SoLuong = item.SoLuong,
            DonGia = item.SanPham.Gia
        };

        _context.CHITIETDONHANG.Add(ct);
    }

    _context.SaveChanges();

    // 🧹 clear giỏ
    HttpContext.Session.Remove("Cart");

    TempData["Success"] = "Đặt hàng thành công!";

    return RedirectToAction("Index", "Home");
}
    }
}