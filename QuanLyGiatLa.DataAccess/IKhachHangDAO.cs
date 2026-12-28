using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.DataAccess
{
    public interface IKhachHangDAO : IBaseDAO<KhachHang>
    {
        Task<List<KhachHang>> SearchAsync(string? tuKhoa);
        Task<bool> TrungSoDienThoaiAsync(string soDienThoai, string boQuaMaKhach);
        Task<bool> CoDonAsync(string maKhach);
    }
}
