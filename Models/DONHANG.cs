using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Store.Models
{
    [Table("DONHANG")]
    public class DONHANG
    {
        [Key]
        [StringLength(20)]
        public string MaDonHang { get; set; } = string.Empty;

        public decimal TongTien { get; set; }

        public DateTime NgayLap { get; set; }

        [Required]
        [StringLength(10)]
        public string MaKH { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string MaNV { get; set; } = string.Empty;

        [StringLength(10)]
        public string? MaKM { get; set; }

        public KHACHHANG? KhachHang { get; set; }
        public NHANVIEN? NhanVien { get; set; }
        public KHUYENMAI? KhuyenMai { get; set; }
        public ICollection<CHITIETDONHANG> CHITIETDONHANGs { get; set; } = new List<CHITIETDONHANG>();
    }
}
