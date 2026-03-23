using System.ComponentModel.DataAnnotations;

namespace Book_Store.Models
{
    public class KHO
    {
        [Key]
        public string MaKho { get; set; }

        public string TenKho { get; set; }
        public string DiaChi { get; set; }
    }
}