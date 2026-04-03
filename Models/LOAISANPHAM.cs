using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Store.Models
{
    [Table("LOAISANPHAM")]
    public class LOAISANPHAM
    {
        [Key]
        [StringLength(10)]
        public string MaLoaiSP { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TenLoai { get; set; } = string.Empty;

        public ICollection<SanPham> SANPHAMs { get; set; } = new List<SanPham>();
        public ICollection<NHACUNGCAP> NHACUNGCAPs { get; set; } = new List<NHACUNGCAP>();
    }
}
