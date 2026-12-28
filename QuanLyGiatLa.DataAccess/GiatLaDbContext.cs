using Microsoft.EntityFrameworkCore;
using QuanLyGiatLa.DataAccess.Entities;
using QuanLyGiatLa.DataAccess.Utilities;

namespace QuanLyGiatLa.DataAccess
{
    public class GiatLaDbContext : DbContext
    {
        // Dùng khi chạy Add-Migration / Update-Database.
        public GiatLaDbContext()
        {
        }

        // Dùng khi DI tạo context.
        public GiatLaDbContext(DbContextOptions<GiatLaDbContext> options) : base(options)
        {
        }

        public DbSet<LoaiDichVu> LoaiDichVus => Set<LoaiDichVu>();
        public DbSet<DichVu> DichVus => Set<DichVu>();
        public DbSet<KhachHang> KhachHangs => Set<KhachHang>();
        public DbSet<NhanVien> NhanViens => Set<NhanVien>();
        public DbSet<DonGiat> DonGiats => Set<DonGiat>();
        public DbSet<ChiTietDon> ChiTietDons => Set<ChiTietDon>();
        public DbSet<DoGiat> DoGiats => Set<DoGiat>();
        public DbSet<PhieuThu> PhieuThus => Set<PhieuThu>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured)
                return;

            // Dữ liệu mẫu được nạp sau khi áp dụng migration và chỉ nạp khi CSDL còn trống.
            optionsBuilder
                .UseSqlServer(CauHinhKetNoi.LayChuoiKetNoi())
                .UseSeeding((context, _) => DuLieuMau.Nap(context))
                .UseAsyncSeeding((context, _, _) =>
                {
                    DuLieuMau.Nap(context);
                    return Task.CompletedTask;
                });
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Khóa, độ dài, kiểu dữ liệu, quan hệ khai báo bằng Data Annotations trong Entities.
            // Ở đây chỉ tắt xóa dây chuyền: dữ liệu đã phát sinh giao dịch thì CSDL cũng chặn xóa.
            foreach (var khoaNgoai in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
                khoaNgoai.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
