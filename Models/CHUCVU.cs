using System.ComponentModel.DataAnnotations;

namespace Book_Store.Models
{
    public class CHUCVU
    {
        [Key]
        public string MaCV { get; set; }

        public string TenChucVu { get; set; }
    }
}