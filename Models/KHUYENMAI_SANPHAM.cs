using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Store.Models
{
    [Table("KHUYENMAI_SANPHAM")]
    public class KHUYENMAI_SANPHAM
    {
        public string MaKM { get; set; } = string.Empty;

        public string MaSP { get; set; } = string.Empty;

        public KHUYENMAI? KhuyenMai { get; set; }
        public SanPham? SanPham { get; set; }
    }
}
