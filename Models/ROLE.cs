using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Store.Models
{
    [Table("ROLE")]
    public class ROLE
    {
        [Key]
        [StringLength(10)]
        public string MaRole { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string TenRole { get; set; } = string.Empty;

        public ICollection<KHACHHANG> KHACHHANGs { get; set; } = new List<KHACHHANG>();
        public ICollection<NHANVIEN> NHANVIENs { get; set; } = new List<NHANVIEN>();
    }
}
