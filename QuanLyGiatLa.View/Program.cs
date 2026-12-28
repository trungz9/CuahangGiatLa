using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using QuanLyGiatLa.Business;
using QuanLyGiatLa.View.Forms;

namespace QuanLyGiatLa.View
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // Số và ngày hiển thị theo kiểu Việt Nam: 150.000 và 31/12/2026.
            var vi = new CultureInfo("vi-VN");
            CultureInfo.DefaultThreadCurrentCulture = vi;
            CultureInfo.DefaultThreadCurrentUICulture = vi;
            CultureInfo.CurrentCulture = vi;
            CultureInfo.CurrentUICulture = vi;

            ApplicationConfiguration.Initialize();

            using ServiceProvider provider = TaoServices().BuildServiceProvider(new ServiceProviderOptions
            {
                ValidateOnBuild = true,   // thiếu đăng ký thì báo lỗi ngay khi mở ứng dụng
                ValidateScopes = true
            });
            using IServiceScope scope = provider.CreateScope();
            Application.Run(scope.ServiceProvider.GetRequiredService<frmChinh>());
        }

        // ---- Dependency injection: form nhận service qua constructor, service nhận DAO qua constructor ----
        internal static ServiceCollection TaoServices()
        {
            var services = new ServiceCollection();
            services.AddBusiness();   // gồm cả tầng DataAccess

            services.AddTransient<frmChinh>();
            services.AddTransient<frmLoaiDichVu>();
            services.AddTransient<frmDichVu>();
            services.AddTransient<frmKhachHang>();
            services.AddTransient<frmNhanVien>();
            services.AddTransient<frmNhanDo>();
            services.AddTransient<frmXuLyDon>();
            services.AddTransient<frmTraDo>();
            services.AddTransient<frmThongKe>();
            return services;
        }
    }
}
