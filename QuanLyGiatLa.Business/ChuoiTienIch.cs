namespace QuanLyGiatLa.Business
{
    internal static class ChuoiTienIch
    {
        // Mã: bỏ khoảng trắng đầu/cuối, viết hoa, để "s01 " và "S01" được coi là trùng.
        public static string ChuanHoaMa(string? ma) => (ma ?? string.Empty).Trim().ToUpperInvariant();

        public static string ChuanHoa(string? chuoi) => (chuoi ?? string.Empty).Trim();

        // Trường không bắt buộc: chuỗi trống được lưu là null.
        public static string? ChuanHoaTuyChon(string? chuoi) => string.IsNullOrWhiteSpace(chuoi) ? null : chuoi.Trim();
    }
}
