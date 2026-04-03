using Book_Store.Models;

namespace Book_Store.Models
{
    public class CartItem
    {
        public SanPham SanPham { get; set; } = new();
        public int SoLuong { get; set; }
    }
}
