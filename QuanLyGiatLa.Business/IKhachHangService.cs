using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.Business
{
    public interface IKhachHangService
    {
        Task<List<KhachHang>> SearchAsync(string? tuKhoa = null);
        Task ThemAsync(KhachHang khach);
        Task SuaAsync(KhachHang khach);
        Task XoaAsync(string maKhach);
    }
}
