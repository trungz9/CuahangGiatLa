using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.Business
{
    public interface ILoaiDichVuService
    {
        Task<List<LoaiDichVu>> SearchAsync(string? tuKhoa = null);
        Task ThemAsync(LoaiDichVu loai);
        Task SuaAsync(LoaiDichVu loai);
        Task XoaAsync(string maLoai);
    }
}
