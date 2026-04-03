using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Store.Models
{
    [Table("NHACUNGCAP")]
    public class NHACUNGCAP
    {
        [Key]
        [StringLength(10)]
        public string MaNCC { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TenNCC { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string MaKho { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string MaLoaiSP { get; set; } = string.Empty;

        public KHO? Kho { get; set; }
        public LOAISANPHAM? LoaiSanPham { get; set; }
    }
}
