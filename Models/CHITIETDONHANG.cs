using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Store.Models
{
    public class CHITIETDONHANG
    {
        public string MaDonHang { get; set; }

        public string MaSP { get; set; }

        public int SoLuong { get; set; }

        public decimal DonGia { get; set; }
    }
}