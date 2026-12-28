using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.Business
{
    public interface IDonGiatService
    {
        Task<List<DonGiat>> SearchAsync(string? tuKhoa = null, TrangThaiDon? trangThai = null);
        Task<DonGiat?> GetChiTietAsync(string maDon);
        Task<Dictionary<TrangThaiDon, int>> DemTheoTrangThaiAsync();

        // Các nghiệp vụ dưới đây ghi nhiều bảng trong một transaction.
        Task<DonGiat> LapDonAsync(YeuCauLapDon yeuCau);
        Task BatDauGiatAsync(string maDon);

        // Trả true nếu mọi món của đơn đã xong và đơn chuyển sang Sẵn sàng trả.
        Task<bool> HoanThanhDoAsync(string maDon, IReadOnlyCollection<string> dsMaDo);

        // Trả số tiền phải hoàn cho khách.
        Task<decimal> HuyDonAsync(string maDon);

        // Trả số điểm khách được cộng.
        Task<int> TraDoAsync(string maDon, decimal soTienThu, HinhThucThanhToan hinhThuc);
    }
}
