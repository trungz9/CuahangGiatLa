using Microsoft.EntityFrameworkCore;
using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.DataAccess.Implements
{
    public sealed class LoaiDichVuDAO : BaseDAO<LoaiDichVu>, ILoaiDichVuDAO
    {
        public LoaiDichVuDAO(GiatLaDbContext context) : base(context)
        {
        }

        public Task<List<LoaiDichVu>> SearchAsync(string? tuKhoa)
        {
            IQueryable<LoaiDichVu> query = context.LoaiDichVus.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(l => l.MaLoai.Contains(tuKhoa) || l.TenLoai.Contains(tuKhoa));
            return query.OrderBy(l => l.MaLoai).ToListAsync();
        }

        public Task<bool> CoDichVuAsync(string maLoai)
        {
            return context.DichVus.AnyAsync(d => d.MaLoai == maLoai);
        }
    }
}
