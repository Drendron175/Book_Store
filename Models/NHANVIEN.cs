using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Store.Models
{
    [Table("NHANVIEN")]
    public class NHANVIEN
    {
        [Key]
        [StringLength(10)]
        public string MaNV { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string HoTenNV { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string MaCV { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string MaKho { get; set; } = string.Empty;

        [StringLength(10)]
        public string? MaRole { get; set; }

        public CHUCVU? ChucVu { get; set; }
        public KHO? Kho { get; set; }
        public ROLE? Role { get; set; }
        public ICollection<KHACHHANG> KHACHHANGs { get; set; } = new List<KHACHHANG>();
        public ICollection<DONHANG> DONHANGs { get; set; } = new List<DONHANG>();
    }
}
