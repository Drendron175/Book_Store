using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Store.Models
{
    [Table("CHITIETDONHANG")]
    public class CHITIETDONHANG
    {
        public string MaDonHang { get; set; } = string.Empty;

        public string MaSP { get; set; } = string.Empty;

        public int SoLuong { get; set; }

        public decimal DonGia { get; set; }

        public DONHANG? DonHang { get; set; }
        public SanPham? SanPham { get; set; }
    }
}
