using Microsoft.Extensions.DependencyInjection;
using QuanLyGiatLa.Business.Implements;
using QuanLyGiatLa.DataAccess;

namespace QuanLyGiatLa.Business
{
    public static class BusinessServiceCollectionExtensions
    {
        // View chỉ gọi AddBusiness; việc đăng ký tầng DataAccess do Business lo.
        public static IServiceCollection AddBusiness(this IServiceCollection services)
        {
            services.AddDataAccess();

            services.AddScoped<IKhoiTaoService, KhoiTaoService>();
            services.AddScoped<ILoaiDichVuService, LoaiDichVuService>();
            services.AddScoped<IDichVuService, DichVuService>();
            services.AddScoped<IDichVuExcelService, DichVuExcelService>();
            services.AddScoped<IKhachHangService, KhachHangService>();
            services.AddScoped<INhanVienService, NhanVienService>();
            services.AddScoped<IDonGiatService, DonGiatService>();
            services.AddScoped<IThongKeService, ThongKeService>();
            return services;
        }
    }
}
