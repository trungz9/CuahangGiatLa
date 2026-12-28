using Microsoft.EntityFrameworkCore;
using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.DataAccess
{
    // Dữ liệu mẫu tạo bằng mã C# qua EF. Chạy lại không tạo trùng vì dừng ngay khi đã có loại dịch vụ.
    internal static class DuLieuMau
    {
        public static void Nap(DbContext context)
        {
            if (context.Set<LoaiDichVu>().Any())
                return;

            DateTime homNay = DateTime.Today;

            context.AddRange(
                new LoaiDichVu { MaLoai = "GS", TenLoai = "Giặt sấy" },
                new LoaiDichVu { MaLoai = "GH", TenLoai = "Giặt hấp" },
                new LoaiDichVu { MaLoai = "LA", TenLoai = "Là ủi" },
                new LoaiDichVu { MaLoai = "VS", TenLoai = "Vệ sinh giày, chăn ga" });

            context.AddRange(
                TaoDichVu("GS01", "Giặt sấy quần áo thường", DonViTinh.Kg, 20000, 12, "GS"),
                TaoDichVu("GS02", "Giặt sấy lấy nhanh", DonViTinh.Kg, 35000, 4, "GS"),
                TaoDichVu("GH01", "Giặt hấp áo vest", DonViTinh.Cai, 60000, 48, "GH"),
                TaoDichVu("GH02", "Giặt hấp bộ vest", DonViTinh.Bo, 100000, 48, "GH"),
                TaoDichVu("LA01", "Là áo sơ mi", DonViTinh.Cai, 10000, 3, "LA"),
                TaoDichVu("VS01", "Giặt chăn", DonViTinh.Cai, 70000, 24, "VS"),
                TaoDichVu("VS02", "Vệ sinh giày thể thao", DonViTinh.Doi, 50000, 24, "VS"));

            context.AddRange(
                new NhanVien { MaNhanVien = "NV01", HoTen = "Lê Thu Hà", SoDienThoai = "0901000001", NgayVaoLam = homNay.AddYears(-2) },
                new NhanVien { MaNhanVien = "NV02", HoTen = "Phạm Quốc Việt", SoDienThoai = "0901000002", NgayVaoLam = homNay.AddMonths(-8) });

            context.AddRange(
                new KhachHang { MaKhach = "KH001", HoTen = "Nguyễn Văn An", SoDienThoai = "0912000001", DiaChi = "12 Cầu Giấy", DiemTichLuy = 120 },
                new KhachHang { MaKhach = "KH002", HoTen = "Trần Thị Bình", SoDienThoai = "0912000002", DiaChi = "5 Xuân Thủy" },
                new KhachHang { MaKhach = "KH003", HoTen = "Hoàng Minh Châu", SoDienThoai = "0912000003" },
                new KhachHang { MaKhach = "KH004", HoTen = "Đỗ Hải Đăng", SoDienThoai = "0912000004", DiaChi = "88 Hồ Tùng Mậu", DiemTichLuy = 310 });

            // Đơn đã trả, đã thu đủ.
            DonGiat daTra = TaoDon(homNay.AddDays(-3).AddHours(9), 1, "KH002", TrangThaiDon.DaTra,
                [("GS01", 4m, 20000m), ("LA01", 3m, 10000m)], ["Túi quần áo thường", "Áo sơ mi trắng", "Áo sơ mi xanh", "Áo sơ mi kẻ"]);
            daTra.NgayTra = homNay.AddDays(-2).AddHours(10);
            daTra.KhachHang = context.Set<KhachHang>().Local.Single(k => k.MaKhach == "KH002");
            daTra.KhachHang.DiemTichLuy = 11;   // 110.000 đ -> 11 điểm
            daTra.PhieuThus.Add(new PhieuThu { SoTien = daTra.TongTien, NgayLap = daTra.NgayTra.Value });

            // Đơn giặt xong, khách trả trước một phần, đang chờ khách tới lấy.
            DonGiat sanSang = TaoDon(homNay.AddDays(-2).AddHours(14), 1, "KH003", TrangThaiDon.SanSang,
                [("VS01", 1m, 70000m), ("VS02", 1m, 50000m)], ["Chăn bông xanh", "Giày trắng size 42"]);
            sanSang.PhieuThus.Add(new PhieuThu { SoTien = 50000, NgayLap = sanSang.NgayNhan });

            // Đơn đang giặt.
            DonGiat dangGiat = TaoDon(homNay.AddDays(-1).AddHours(16), 1, "KH002", TrangThaiDon.DangGiat,
                [("GH01", 2m, 60000m)], ["Áo vest đen", "Áo vest xám"]);

            context.AddRange(daTra, sanSang, dangGiat);
            context.SaveChanges();
        }

        private static DichVu TaoDichVu(string ma, string ten, DonViTinh donVi, decimal gia, int soGio, string maLoai)
        {
            return new DichVu { MaDichVu = ma, TenDichVu = ten, DonViTinh = donVi, DonGia = gia, SoGioXuLy = soGio, MaLoai = maLoai };
        }

        private static DonGiat TaoDon(DateTime ngayNhan, int soThuTu, string maKhach, TrangThaiDon trangThai,
            (string MaDichVu, decimal SoLuong, decimal DonGia)[] dichVu, string[] doGiat)
        {
            var don = new DonGiat
            {
                MaDon = $"DG{ngayNhan:yyMMdd}-{soThuTu:000}",
                MaKhach = maKhach,
                MaNhanVien = "NV01",
                NgayNhan = ngayNhan,
                NgayHenTra = ngayNhan.AddHours(48),
                TrangThai = trangThai,
                ChiTietDons = dichVu.Select(d => new ChiTietDon
                {
                    MaDichVu = d.MaDichVu,
                    SoLuong = d.SoLuong,
                    DonGia = d.DonGia,
                    ThanhTien = d.SoLuong * d.DonGia
                }).ToList()
            };
            don.TienDichVu = don.TongTien = don.ChiTietDons.Sum(c => c.ThanhTien);

            for (int i = 0; i < doGiat.Length; i++)
            {
                don.DoGiats.Add(new DoGiat
                {
                    MaDo = $"{don.MaDon}.{i + 1:00}",
                    MoTa = doGiat[i],
                    TrangThai = trangThai == TrangThaiDon.DangGiat ? TrangThaiDo.DangGiat : TrangThaiDo.DaXong
                });
            }
            return don;
        }
    }
}
