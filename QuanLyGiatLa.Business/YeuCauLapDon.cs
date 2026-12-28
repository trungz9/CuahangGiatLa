using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.Business
{
    // Dữ liệu form Nhận đồ gửi xuống. Không có đơn giá và tổng tiền: Business tự lấy giá từ CSDL và tính.
    public sealed class YeuCauLapDon
    {
        public string MaKhach { get; init; } = string.Empty;
        public string MaNhanVien { get; init; } = string.Empty;
        public DateTime NgayHenTra { get; init; }
        public string? GhiChu { get; init; }
        public decimal TraTruoc { get; init; }
        public HinhThucThanhToan HinhThuc { get; init; }
        public IReadOnlyList<DichVuChon> DichVus { get; init; } = [];
        public IReadOnlyList<MonDo> MonDos { get; init; } = [];
    }

    public sealed record DichVuChon(string MaDichVu, decimal SoLuong);

    public sealed record MonDo(string MoTa, string? TinhTrang);
}
