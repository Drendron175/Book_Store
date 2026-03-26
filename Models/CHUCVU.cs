using System.ComponentModel.DataAnnotations;

namespace Book_Store.Models
{
    public class CHUCVU
    {
        public int Id { get; set; }

        [Required]
public string? HoTen { get; set; }
public string Email { get; set; } = "";
public string Password { get; set; } = "";
    }
}