using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.DataAccess
{
    public interface IDonGiatDAO : IBaseDAO<DonGiat>
    {
        // Danh sách kèm khách, nhân viên, phiếu thu.
        Task<List<DonGiat>> SearchAsync(string? tuKhoa, TrangThaiDon? trangThai);

        // Một đơn kèm toàn bộ dịch vụ, món đồ, phiếu thu; chỉ để xem.
        Task<DonGiat?> GetChiTietAsync(string maDon);

        // Một đơn kèm khách, món đồ, phiếu thu; được theo dõi để cập nhật trong transaction.
        Task<DonGiat?> GetDeCapNhatAsync(string maDon);

        // Mã đơn lớn nhất bắt đầu bằng tiền tố, null nếu chưa có.
        Task<string?> GetMaLonNhatAsync(string tienTo);

        Task<Dictionary<TrangThaiDon, int>> DemTheoTrangThaiAsync();
    }
}
