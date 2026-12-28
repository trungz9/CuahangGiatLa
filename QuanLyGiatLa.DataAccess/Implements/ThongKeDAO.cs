using Microsoft.EntityFrameworkCore;
using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.DataAccess.Implements
{
    public sealed class ThongKeDAO : IThongKeDAO
    {
        private readonly GiatLaDbContext context;

        public ThongKeDAO(GiatLaDbContext context)
        {
            this.context = context;
        }

        public async Task<List<DoanhThuNgay>> DoanhThuTheoNgayAsync(DateTime tuNgay, DateTime denTruoc)
        {
            var ds = await context.PhieuThus
                .Where(p => p.NgayLap >= tuNgay && p.NgayLap < denTruoc)
                .GroupBy(p => p.NgayLap.Date)
                .Select(g => new
                {
                    Ngay = g.Key,
                    Thu = g.Sum(p => p.Loai == LoaiPhieu.Thu ? p.SoTien : 0m),
                    Hoan = g.Sum(p => p.Loai == LoaiPhieu.HoanTien ? p.SoTien : 0m)
                })
                .OrderBy(x => x.Ngay)
                .ToListAsync();
            return ds.Select(x => new DoanhThuNgay(x.Ngay, x.Thu, x.Hoan)).ToList();
        }

        // Nối 4 bảng: ChiTietDon, DonGiat, DichVu, LoaiDichVu. Không tính đơn đã hủy.
        public async Task<List<DoanhThuDichVu>> DoanhThuTheoDichVuAsync(DateTime tuNgay, DateTime denTruoc)
        {
            var ds = await (
                from ct in context.ChiTietDons
                join don in context.DonGiats on ct.MaDon equals don.MaDon
                join dv in context.DichVus on ct.MaDichVu equals dv.MaDichVu
                join loai in context.LoaiDichVus on dv.MaLoai equals loai.MaLoai
                where don.NgayNhan >= tuNgay && don.NgayNhan < denTruoc && don.TrangThai != TrangThaiDon.DaHuy
                group ct by new { loai.TenLoai, dv.MaDichVu, dv.TenDichVu } into g
                select new
                {
                    g.Key.TenLoai,
                    g.Key.TenDichVu,
                    SoDon = g.Count(),
                    SoLuong = g.Sum(c => c.SoLuong),
                    ThanhTien = g.Sum(c => c.ThanhTien)
                })
                .OrderByDescending(x => x.ThanhTien)
                .ToListAsync();
            return ds.Select(x => new DoanhThuDichVu(x.TenLoai, x.TenDichVu, x.SoDon, x.SoLuong, x.ThanhTien)).ToList();
        }
    }
}
