using Microsoft.EntityFrameworkCore;
using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.DataAccess.Implements
{
    public sealed class DonGiatDAO : BaseDAO<DonGiat>, IDonGiatDAO
    {
        public DonGiatDAO(GiatLaDbContext context) : base(context)
        {
        }

        public Task<List<DonGiat>> SearchAsync(string? tuKhoa, TrangThaiDon? trangThai)
        {
            IQueryable<DonGiat> query = context.DonGiats.AsNoTracking()
                .Include(d => d.KhachHang)
                .Include(d => d.NhanVien)
                .Include(d => d.PhieuThus);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(d => d.MaDon.Contains(tuKhoa)
                    || d.KhachHang!.HoTen.Contains(tuKhoa)
                    || d.KhachHang.SoDienThoai.Contains(tuKhoa));
            if (trangThai.HasValue)
                query = query.Where(d => d.TrangThai == trangThai.Value);

            return query.OrderByDescending(d => d.NgayNhan).ThenByDescending(d => d.MaDon).ToListAsync();
        }

        public Task<DonGiat?> GetChiTietAsync(string maDon)
        {
            return context.DonGiats.AsNoTracking().AsSplitQuery()
                .Include(d => d.KhachHang)
                .Include(d => d.NhanVien)
                .Include(d => d.ChiTietDons).ThenInclude(c => c.DichVu)
                .Include(d => d.DoGiats)
                .Include(d => d.PhieuThus)
                .FirstOrDefaultAsync(d => d.MaDon == maDon);
        }

        public Task<DonGiat?> GetDeCapNhatAsync(string maDon)
        {
            return context.DonGiats.AsSplitQuery()
                .Include(d => d.KhachHang)
                .Include(d => d.DoGiats)
                .Include(d => d.PhieuThus)
                .FirstOrDefaultAsync(d => d.MaDon == maDon);
        }

        public Task<string?> GetMaLonNhatAsync(string tienTo)
        {
            return context.DonGiats
                .Where(d => d.MaDon.StartsWith(tienTo))
                .MaxAsync(d => (string?)d.MaDon);
        }

        public Task<Dictionary<TrangThaiDon, int>> DemTheoTrangThaiAsync()
        {
            return context.DonGiats
                .GroupBy(d => d.TrangThai)
                .Select(g => new { g.Key, SoDon = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.SoDon);
        }
    }
}
