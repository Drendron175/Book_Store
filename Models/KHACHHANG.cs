using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Store.Models
{
    [Table("KHACHHANG")]
    public class KHACHHANG
    {
        [Key]
        [StringLength(10)]
        public string MaKH { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string SDT { get; set; } = string.Empty;

        [StringLength(200)]
        public string? DiaChi { get; set; }

        [StringLength(10)]
        public string? MaNV { get; set; }

        [StringLength(10)]
        public string? MaRole { get; set; }

        [NotMapped]
        public string? MaNV_PhuTrach
        {
            get => MaNV;
            set => MaNV = value;
        }

        [NotMapped]
        public string Email { get; set; } = "";

        [NotMapped]
        public string Password { get; set; } = "";

        public NHANVIEN? NhanVienPhuTrach { get; set; }
        public ROLE? Role { get; set; }
        public ICollection<DONHANG> DONHANGs { get; set; } = new List<DONHANG>();
    }
}
