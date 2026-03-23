using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Book_Store.Models;

namespace Book_Store.Controllers
{
    public class CartController : Controller
    {
        // Lấy giỏ hàng từ session
        private List<CartItem> GetCart()
        {
            var session = HttpContext.Session.GetString("Cart");

            if (session != null)
                return JsonConvert.DeserializeObject<List<CartItem>>(session);

            return new List<CartItem>();
        }

        // Lưu giỏ hàng
        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));
        }

        // Hiển thị giỏ hàng
        public IActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        // Thêm vào giỏ
        public IActionResult AddToCart(int id)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.Id == id);

            if (item != null)
            {
                item.SoLuong++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    Id = id,
                    TenSP = "Sản phẩm " + id, // tạm
                    SoLuong = 1,
                    Gia = 100000
                });
            }

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        // Xóa sản phẩm
        public IActionResult Remove(int id)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.Id == id);
            if (item != null)
                cart.Remove(item);

            SaveCart(cart);
            return RedirectToAction("Index");
        }
    }
}