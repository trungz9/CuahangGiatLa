using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.DataAccess
{
    public interface INhanVienDAO : IBaseDAO<NhanVien>
    {
        Task<List<NhanVien>> SearchAsync(string? tuKhoa, bool chiDangLam);
        Task<bool> CoDonAsync(string maNhanVien);
    }
}
