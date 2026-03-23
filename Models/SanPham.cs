using System.ComponentModel.DataAnnotations;

namespace Book_Store.Models
{
    public class SanPham
    {
        [Key]
        public string MaSP { get; set; } = "";

        public string TenSP { get; set; } = "";

        public decimal GiaSanPham { get; set; }

        public int SLSanPham { get; set; }

        // ✅ đúng theo database
        public string LoaiSanPham { get; set; } = "";

        public string HinhAnh { get; set; } = "";
    }
}