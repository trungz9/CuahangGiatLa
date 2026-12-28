using System.Configuration;

namespace QuanLyGiatLa.DataAccess.Utilities
{
    // Đọc chuỗi kết nối "QuanLyGiatLaDb" từ App.config của project View.
    public static class CauHinhKetNoi
    {
        public const string TenChuoiKetNoi = "QuanLyGiatLaDb";

        public static string LayChuoiKetNoi()
        {
            string? chuoi = ConfigurationManager.ConnectionStrings[TenChuoiKetNoi]?.ConnectionString;
            if (!string.IsNullOrWhiteSpace(chuoi))
                return chuoi;

            // Khi chạy Add-Migration / Update-Database, tiến trình là công cụ ef chứ không phải ứng dụng,
            // nên đọc trực tiếp file cấu hình đã được build ra cạnh file dll.
            foreach (string file in Directory.GetFiles(AppContext.BaseDirectory, "*.dll.config"))
            {
                var map = new ExeConfigurationFileMap { ExeConfigFilename = file };
                chuoi = ConfigurationManager.OpenMappedExeConfiguration(map, ConfigurationUserLevel.None)
                    .ConnectionStrings.ConnectionStrings[TenChuoiKetNoi]?.ConnectionString;
                if (!string.IsNullOrWhiteSpace(chuoi))
                    return chuoi;
            }

            throw new InvalidOperationException($"Không tìm thấy chuỗi kết nối '{TenChuoiKetNoi}' trong App.config.");
        }
    }
}
