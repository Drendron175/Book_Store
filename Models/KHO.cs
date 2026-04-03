using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Store.Models
{
    [Table("KHO")]
    public class KHO
    {
        [Key]
        [StringLength(10)]
        public string MaKho { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TenKho { get; set; }
            = string.Empty;

        [Required]
        [StringLength(200)]
        public string DiaChi { get; set; }
            = string.Empty;

        public ICollection<NHANVIEN> NHANVIENs { get; set; } = new List<NHANVIEN>();
        public ICollection<NHACUNGCAP> NHACUNGCAPs { get; set; } = new List<NHACUNGCAP>();
    }
}
