using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Store.Models
{
    [Table("SANPHAM")]
    public class SanPham
    {
        [Key]
        [StringLength(10)]
        public string MaSP { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TenSP { get; set; } = string.Empty;

        [StringLength(100)]
        public string? TenTacGia { get; set; }

        [Column("GiaSanPham")]
        public decimal GiaSanPham { get; set; }

        public int SLSanPham { get; set; }

        [Required]
        [StringLength(10)]
        public string MaLoaiSP { get; set; } = string.Empty;

        [NotMapped]
        public decimal Gia
        {
            get => GiaSanPham;
            set => GiaSanPham = value;
        }

        [NotMapped]
        public string? HinhAnh { get; set; }

        [NotMapped]
        public string? MaTG { get; set; }

        [NotMapped]
        public string? LoaiSanPham
        {
            get => MaLoaiSP;
            set => MaLoaiSP = value ?? string.Empty;
        }

        public LOAISANPHAM? LoaiSanPhamNavigation { get; set; }
        public ICollection<CHITIETDONHANG> CHITIETDONHANGs { get; set; } = new List<CHITIETDONHANG>();
        public ICollection<KHUYENMAI_SANPHAM> KHUYENMAI_SANPHAMs { get; set; } = new List<KHUYENMAI_SANPHAM>();
    }
}
