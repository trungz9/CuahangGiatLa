using Microsoft.EntityFrameworkCore;
using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.DataAccess.Implements
{
    public sealed class KhachHangDAO : BaseDAO<KhachHang>, IKhachHangDAO
    {
        public KhachHangDAO(GiatLaDbContext context) : base(context)
        {
        }

        public Task<List<KhachHang>> SearchAsync(string? tuKhoa)
        {
            IQueryable<KhachHang> query = context.KhachHangs.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(k => k.MaKhach.Contains(tuKhoa) || k.HoTen.Contains(tuKhoa) || k.SoDienThoai.Contains(tuKhoa));
            return query.OrderBy(k => k.MaKhach).ToListAsync();
        }

        public Task<bool> TrungSoDienThoaiAsync(string soDienThoai, string boQuaMaKhach)
        {
            return context.KhachHangs.AnyAsync(k => k.SoDienThoai == soDienThoai && k.MaKhach != boQuaMaKhach);
        }

        public Task<bool> CoDonAsync(string maKhach)
        {
            return context.DonGiats.AnyAsync(d => d.MaKhach == maKhach);
        }
    }
}
