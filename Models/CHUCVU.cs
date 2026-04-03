using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Store.Models
{
    [Table("CHUCVU")]
    public class CHUCVU
    {
        [Key]
        [StringLength(10)]
        public string MaCV { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TenChucVu { get; set; } = string.Empty;

        public ICollection<NHANVIEN> NHANVIENs { get; set; } = new List<NHANVIEN>();
    }
}
