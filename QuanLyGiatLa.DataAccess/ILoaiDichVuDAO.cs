using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.DataAccess
{
    public interface ILoaiDichVuDAO : IBaseDAO<LoaiDichVu>
    {
        Task<List<LoaiDichVu>> SearchAsync(string? tuKhoa);
        Task<bool> CoDichVuAsync(string maLoai);
    }
}
