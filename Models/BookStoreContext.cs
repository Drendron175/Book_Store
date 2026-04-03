using Microsoft.EntityFrameworkCore;
namespace Book_Store.Models
{
    public class BookStoreContext : DbContext
    {
        public BookStoreContext(DbContextOptions<BookStoreContext> options)
            : base(options)
        {
        }
        public DbSet<DONHANG> DONHANG { get; set; } = null!;
        public DbSet<CHITIETDONHANG> CHITIETDONHANG { get; set; } = null!;
        public DbSet<SanPham> SanPhams { get; set; } = null!;
        public DbSet<CHUCVU> CHUCVUs { get; set; } = null!;
        public DbSet<KHACHHANG> KHACHHANG { get; set; } = null!;
        public DbSet<KHO> KHO { get; set; } = null!;
        public DbSet<LOAISANPHAM> LOAISANPHAM { get; set; } = null!;
        public DbSet<KHUYENMAI> KHUYENMAI { get; set; } = null!;
        public DbSet<KHUYENMAI_SANPHAM> KHUYENMAI_SANPHAM { get; set; } = null!;
        public DbSet<ROLE> ROLE { get; set; } = null!;
        public DbSet<NHANVIEN> NHANVIEN { get; set; } = null!;
        public DbSet<NHACUNGCAP> NHACUNGCAP { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SanPham>().ToTable("SANPHAM");
            modelBuilder.Entity<CHITIETDONHANG>()
                .HasKey(x => new { x.MaDonHang, x.MaSP });
            modelBuilder.Entity<KHUYENMAI_SANPHAM>()
                .HasKey(x => new { x.MaKM, x.MaSP });

            modelBuilder.Entity<KHACHHANG>()
                .HasIndex(x => x.SDT)
                .IsUnique();

            modelBuilder.Entity<KHUYENMAI>()
                .Property(x => x.NgayBatDau)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<DONHANG>()
                .Property(x => x.NgayLap)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<SanPham>()
                .HasOne(x => x.LoaiSanPhamNavigation)
                .WithMany(x => x.SANPHAMs)
                .HasForeignKey(x => x.MaLoaiSP);

            modelBuilder.Entity<NHANVIEN>()
                .HasOne(x => x.ChucVu)
                .WithMany(x => x.NHANVIENs)
                .HasForeignKey(x => x.MaCV);

            modelBuilder.Entity<NHANVIEN>()
                .HasOne(x => x.Kho)
                .WithMany(x => x.NHANVIENs)
                .HasForeignKey(x => x.MaKho);

            modelBuilder.Entity<NHANVIEN>()
                .HasOne(x => x.Role)
                .WithMany(x => x.NHANVIENs)
                .HasForeignKey(x => x.MaRole);

            modelBuilder.Entity<KHACHHANG>()
                .HasOne(x => x.NhanVienPhuTrach)
                .WithMany(x => x.KHACHHANGs)
                .HasForeignKey(x => x.MaNV);

            modelBuilder.Entity<KHACHHANG>()
                .HasOne(x => x.Role)
                .WithMany(x => x.KHACHHANGs)
                .HasForeignKey(x => x.MaRole);

            modelBuilder.Entity<NHACUNGCAP>()
                .HasOne(x => x.Kho)
                .WithMany(x => x.NHACUNGCAPs)
                .HasForeignKey(x => x.MaKho);

            modelBuilder.Entity<NHACUNGCAP>()
                .HasOne(x => x.LoaiSanPham)
                .WithMany(x => x.NHACUNGCAPs)
                .HasForeignKey(x => x.MaLoaiSP);

            modelBuilder.Entity<CHITIETDONHANG>()
                .HasOne(x => x.DonHang)
                .WithMany(x => x.CHITIETDONHANGs)
                .HasForeignKey(x => x.MaDonHang);

            modelBuilder.Entity<CHITIETDONHANG>()
                .HasOne(x => x.SanPham)
                .WithMany(x => x.CHITIETDONHANGs)
                .HasForeignKey(x => x.MaSP);

            modelBuilder.Entity<DONHANG>()
                .HasOne(x => x.KhachHang)
                .WithMany(x => x.DONHANGs)
                .HasForeignKey(x => x.MaKH);

            modelBuilder.Entity<DONHANG>()
                .HasOne(x => x.NhanVien)
                .WithMany(x => x.DONHANGs)
                .HasForeignKey(x => x.MaNV);

            modelBuilder.Entity<DONHANG>()
                .HasOne(x => x.KhuyenMai)
                .WithMany(x => x.DONHANGs)
                .HasForeignKey(x => x.MaKM);

            modelBuilder.Entity<KHUYENMAI_SANPHAM>()
                .HasOne(x => x.KhuyenMai)
                .WithMany(x => x.KHUYENMAI_SANPHAMs)
                .HasForeignKey(x => x.MaKM);

            modelBuilder.Entity<KHUYENMAI_SANPHAM>()
                .HasOne(x => x.SanPham)
                .WithMany(x => x.KHUYENMAI_SANPHAMs)
                .HasForeignKey(x => x.MaSP);
        }
    }
}
