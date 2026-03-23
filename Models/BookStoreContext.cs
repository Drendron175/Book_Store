using Microsoft.EntityFrameworkCore;

namespace Book_Store.Models
{
    public class BookStoreContext : DbContext
    {
        public BookStoreContext(DbContextOptions<BookStoreContext> options)
            : base(options)
        {
        }

        public DbSet<KHO> KHO { get; set; } = null!;
        public DbSet<CHUCVU> CHUCVU { get; set; } = null!;
        public DbSet<SanPham> SanPhams { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SanPham>().ToTable("SANPHAM");
        }
    }
}