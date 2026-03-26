using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Store.Models
{
    public class SanPham
    {
        [Key]
        public string MaSP { get; set; }

public string? TenSP { get; set; }

        [Column("GiaSanPham")]
        public decimal Gia { get; set; }

        public int SLSanPham { get; set; }

public string? HinhAnh { get; set; }
public string? MaTG { get; set; }
public string? LoaiSanPham { get; set; }
    }
}