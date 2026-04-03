using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Store.Models
{
    [Table("KHUYENMAI")]
    public class KHUYENMAI
    {
        [Key]
        [StringLength(10)]
        public string MaKM { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TenKM { get; set; } = string.Empty;

        public int PhanTramGiam { get; set; }

        public DateTime NgayBatDau { get; set; }

        public DateTime? NgayKetThuc { get; set; }

        public ICollection<KHUYENMAI_SANPHAM> KHUYENMAI_SANPHAMs { get; set; } = new List<KHUYENMAI_SANPHAM>();
        public ICollection<DONHANG> DONHANGs { get; set; } = new List<DONHANG>();
    }
}
