using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.DataAccess
{
    public interface IDichVuDAO : IBaseDAO<DichVu>
    {
        Task<List<DichVu>> SearchAsync(string? tuKhoa, string? maLoai);
        Task<bool> CoTrongDonAsync(string maDichVu);
    }
}
