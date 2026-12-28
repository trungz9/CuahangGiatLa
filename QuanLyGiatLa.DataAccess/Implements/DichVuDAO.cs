using Microsoft.EntityFrameworkCore;
using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.DataAccess.Implements
{
    public sealed class DichVuDAO : BaseDAO<DichVu>, IDichVuDAO
    {
        public DichVuDAO(GiatLaDbContext context) : base(context)
        {
        }

        public Task<List<DichVu>> SearchAsync(string? tuKhoa, string? maLoai)
        {
            IQueryable<DichVu> query = context.DichVus.AsNoTracking().Include(d => d.LoaiDichVu);
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(d => d.MaDichVu.Contains(tuKhoa) || d.TenDichVu.Contains(tuKhoa));
            if (!string.IsNullOrEmpty(maLoai))
                query = query.Where(d => d.MaLoai == maLoai);
            return query.OrderBy(d => d.MaDichVu).ToListAsync();
        }

        public Task<bool> CoTrongDonAsync(string maDichVu)
        {
            return context.ChiTietDons.AnyAsync(c => c.MaDichVu == maDichVu);
        }
    }
}
