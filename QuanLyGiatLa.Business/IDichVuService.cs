using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.Business
{
    public interface IDichVuService
    {
        Task<List<DichVu>> SearchAsync(string? tuKhoa = null, string? maLoai = null);
        Task ThemAsync(DichVu dichVu);
        Task SuaAsync(DichVu dichVu);
        Task XoaAsync(string maDichVu);
    }
}
