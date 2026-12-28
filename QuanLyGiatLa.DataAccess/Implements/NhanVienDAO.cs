using Microsoft.EntityFrameworkCore;
using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.DataAccess.Implements
{
    public sealed class NhanVienDAO : BaseDAO<NhanVien>, INhanVienDAO
    {
        public NhanVienDAO(GiatLaDbContext context) : base(context)
        {
        }

        public Task<List<NhanVien>> SearchAsync(string? tuKhoa, bool chiDangLam)
        {
            IQueryable<NhanVien> query = context.NhanViens.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(n => n.MaNhanVien.Contains(tuKhoa) || n.HoTen.Contains(tuKhoa) || n.SoDienThoai.Contains(tuKhoa));
            if (chiDangLam)
                query = query.Where(n => n.DangLam);
            return query.OrderBy(n => n.MaNhanVien).ToListAsync();
        }

        public Task<bool> CoDonAsync(string maNhanVien)
        {
            return context.DonGiats.AnyAsync(d => d.MaNhanVien == maNhanVien);
        }
    }
}
