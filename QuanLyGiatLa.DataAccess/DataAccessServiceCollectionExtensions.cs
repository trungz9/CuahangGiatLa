using Microsoft.Extensions.DependencyInjection;
using QuanLyGiatLa.DataAccess.Implements;

namespace QuanLyGiatLa.DataAccess
{
    public static class DataAccessServiceCollectionExtensions
    {
        // Đăng ký Scoped: mỗi form mở trong một scope, các DAO trong scope dùng chung một GiatLaDbContext
        // nên IDataBaseDAO gộp được nhiều DAO vào cùng một transaction.
        public static IServiceCollection AddDataAccess(this IServiceCollection services)
        {
            services.AddDbContext<GiatLaDbContext>();

            services.AddScoped<IDataBaseDAO, DataBaseDAO>();
            services.AddScoped<ILoaiDichVuDAO, LoaiDichVuDAO>();
            services.AddScoped<IDichVuDAO, DichVuDAO>();
            services.AddScoped<IKhachHangDAO, KhachHangDAO>();
            services.AddScoped<INhanVienDAO, NhanVienDAO>();
            services.AddScoped<IDonGiatDAO, DonGiatDAO>();
            services.AddScoped<IPhieuThuDAO, PhieuThuDAO>();
            services.AddScoped<IThongKeDAO, ThongKeDAO>();
            return services;
        }
    }
}
