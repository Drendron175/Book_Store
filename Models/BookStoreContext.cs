using Microsoft.EntityFrameworkCore;
using Book_Store.Models;
namespace Book_Store.Models
{
    public class BookStoreContext : DbContext
    {
        public BookStoreContext(DbContextOptions<BookStoreContext> options)
            : base(options)
        {
        }
public DbSet<DONHANG> DONHANG { get; set; }
public DbSet<CHITIETDONHANG> CHITIETDONHANG { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<CHUCVU> CHUCVUs { get; set; }
        public DbSet<KHACHHANG> KHACHHANG { get; set; }
        public DbSet<KHO> KHO { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SanPham>().ToTable("SANPHAM");
            modelBuilder.Entity<CHITIETDONHANG>()
                .HasKey(x => new { x.MaDonHang, x.MaSP });
        }
        
    }
}