using System.ComponentModel.DataAnnotations;

namespace Book_Store.Models
{
    public class DONHANG
    {
        [Key]
        public string MaDonHang { get; set; }

        public decimal TongTien { get; set; }

        public DateTime NgayLap { get; set; }

        public string MaKH { get; set; }

        public string MaNV { get; set; }

        public string MaKM { get; set; }
    }
}