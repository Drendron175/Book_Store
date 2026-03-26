using System.ComponentModel.DataAnnotations;

namespace Book_Store.Models
{
    public class KHACHHANG
    {
        [Key]
        public string MaKH { get; set; } = "";

        public string? HoTen { get; set; }

        public string? SDT { get; set; }

        public string? DiaChi { get; set; }

        public string? MaNV_PhuTrach { get; set; }

        public string Email { get; set; } = "";

        public string Password { get; set; } = "";
    }
}