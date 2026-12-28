using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.Business
{
    public interface INhanVienService
    {
        Task<List<NhanVien>> SearchAsync(string? tuKhoa = null, bool chiDangLam = false);
        Task ThemAsync(NhanVien nhanVien);
        Task SuaAsync(NhanVien nhanVien);
        Task XoaAsync(string maNhanVien);
    }
}
