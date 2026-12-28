using System.ComponentModel.DataAnnotations;
using QuanLyGiatLa.DataAccess;
using QuanLyGiatLa.DataAccess.Entities;
using QuanLyGiatLa.DataAccess.Utilities;

namespace QuanLyGiatLa.Business.Implements
{
    // Vòng đời một đơn: Đã nhận -> Đang giặt -> Sẵn sàng trả -> Đã trả. Chỉ hủy được khi còn "Đã nhận".
    // Mỗi nghiệp vụ ghi nhiều bảng nên chạy trong TrongTransactionAsync: xong hết mới lưu, lỗi thì hoàn tác toàn bộ.
    public sealed class DonGiatService : IDonGiatService
    {
        private readonly IDonGiatDAO donGiatDao;
        private readonly IDichVuDAO dichVuDao;
        private readonly IKhachHangDAO khachHangDao;
        private readonly INhanVienDAO nhanVienDao;
        private readonly IPhieuThuDAO phieuThuDao;
        private readonly IDataBaseDAO database;

        public DonGiatService(IDonGiatDAO donGiatDao, IDichVuDAO dichVuDao, IKhachHangDAO khachHangDao,
            INhanVienDAO nhanVienDao, IPhieuThuDAO phieuThuDao, IDataBaseDAO database)
        {
            this.donGiatDao = donGiatDao;
            this.dichVuDao = dichVuDao;
            this.khachHangDao = khachHangDao;
            this.nhanVienDao = nhanVienDao;
            this.phieuThuDao = phieuThuDao;
            this.database = database;
        }

        public Task<List<DonGiat>> SearchAsync(string? tuKhoa = null, TrangThaiDon? trangThai = null)
            => donGiatDao.SearchAsync(tuKhoa?.Trim(), trangThai);

        public Task<DonGiat?> GetChiTietAsync(string maDon) => donGiatDao.GetChiTietAsync(maDon);

        public Task<Dictionary<TrangThaiDon, int>> DemTheoTrangThaiAsync() => donGiatDao.DemTheoTrangThaiAsync();

        // Ghi 4 bảng: DonGiat, ChiTietDon, DoGiat và PhieuThu (nếu khách trả trước).
        public async Task<DonGiat> LapDonAsync(YeuCauLapDon yeuCau)
        {
            // Kiểm tra không cần CSDL thì làm trước khi mở transaction.
            if (string.IsNullOrWhiteSpace(yeuCau.MaKhach))
                throw new ValidationException("Vui lòng chọn khách hàng.");
            if (string.IsNullOrWhiteSpace(yeuCau.MaNhanVien))
                throw new ValidationException("Vui lòng chọn nhân viên nhận đồ.");
            if (yeuCau.DichVus.Count == 0)
                throw new ValidationException("Đơn phải có ít nhất một dịch vụ.");
            if (yeuCau.DichVus.Select(d => d.MaDichVu).Distinct().Count() != yeuCau.DichVus.Count)
                throw new ValidationException("Mỗi dịch vụ chỉ được có một dòng trong đơn.");
            if (yeuCau.MonDos.Count == 0)
                throw new ValidationException("Vui lòng ghi ít nhất một món đồ khách gửi.");
            if (yeuCau.MonDos.Count > 99)
                throw new ValidationException("Một đơn tối đa 99 món đồ.");
            if (yeuCau.TraTruoc < 0)
                throw new ValidationException("Tiền trả trước không được âm.");

            return await TrongTransactionAsync(async () =>
            {
                KhachHang khach = await khachHangDao.GetByIdAsync(yeuCau.MaKhach)
                    ?? throw new InvalidOperationException("Không tìm thấy khách hàng.");
                NhanVien? nhanVien = await nhanVienDao.GetByIdAsync(yeuCau.MaNhanVien);
                if (nhanVien is not { DangLam: true })
                    throw new InvalidOperationException("Nhân viên không tồn tại hoặc đã nghỉ làm.");

                DateTime bayGio = DateTime.Now;
                var don = new DonGiat
                {
                    MaDon = await SinhMaDonAsync(bayGio),
                    MaKhach = khach.MaKhach,
                    MaNhanVien = nhanVien.MaNhanVien,
                    NgayNhan = bayGio,
                    NgayHenTra = yeuCau.NgayHenTra,
                    GhiChu = ChuoiTienIch.ChuanHoaTuyChon(yeuCau.GhiChu)
                };

                int soGioCan = 0;
                foreach (DichVuChon chon in yeuCau.DichVus)
                {
                    DichVu dichVu = await dichVuDao.GetByIdAsync(chon.MaDichVu)
                        ?? throw new InvalidOperationException($"Không tìm thấy dịch vụ {chon.MaDichVu}.");
                    if (dichVu.DonViTinh != DonViTinh.Kg && chon.SoLuong != decimal.Truncate(chon.SoLuong))
                        throw new ValidationException(
                            $"\"{dichVu.TenDichVu}\" tính theo {dichVu.DonViTinh.TenHienThi().ToLower()} nên số lượng phải là số nguyên.");

                    var chiTiet = new ChiTietDon
                    {
                        MaDichVu = dichVu.MaDichVu,
                        SoLuong = chon.SoLuong,
                        DonGia = dichVu.DonGia,
                        ThanhTien = ChinhSachKhachHang.LamTron(chon.SoLuong * dichVu.DonGia)
                    };
                    EntityValidator.ThrowIfInvalid(chiTiet);
                    don.ChiTietDons.Add(chiTiet);
                    soGioCan = Math.Max(soGioCan, dichVu.SoGioXuLy);
                }

                if (don.NgayHenTra < bayGio.AddHours(soGioCan))
                    throw new ValidationException(
                        $"Ngày hẹn trả quá sớm: các dịch vụ đã chọn cần ít nhất {soGioCan} giờ, tức sau {bayGio.AddHours(soGioCan):HH:mm dd/MM/yyyy}.");

                TienDon tien = ChinhSachKhachHang.TinhTien(don.ChiTietDons.Select(c => c.ThanhTien), khach.DiemTichLuy);
                don.TienDichVu = tien.TienDichVu;
                don.GiamGia = tien.GiamGia;
                don.TongTien = tien.TongTien;
                if (yeuCau.TraTruoc > don.TongTien)
                    throw new ValidationException($"Tiền trả trước không được lớn hơn tổng tiền ({don.TongTien:N0} đ).");

                int soThuTu = 1;
                foreach (MonDo mon in yeuCau.MonDos)
                {
                    var doGiat = new DoGiat
                    {
                        MaDo = $"{don.MaDon}.{soThuTu++:00}",
                        MaDon = don.MaDon,
                        MoTa = ChuoiTienIch.ChuanHoa(mon.MoTa),
                        TinhTrang = ChuoiTienIch.ChuanHoaTuyChon(mon.TinhTrang)
                    };
                    EntityValidator.ThrowIfInvalid(doGiat);
                    don.DoGiats.Add(doGiat);
                }

                EntityValidator.ThrowIfInvalid(don);
                await donGiatDao.AddAsync(don);   // EF ghi DonGiat rồi ChiTietDon và DoGiat
                await LapPhieuAsync(don.MaDon, LoaiPhieu.Thu, yeuCau.TraTruoc, yeuCau.HinhThuc);
                return don;
            });
        }

        // Ghi 2 bảng: DonGiat, DoGiat.
        public Task BatDauGiatAsync(string maDon)
        {
            return TrongTransactionAsync(async () =>
            {
                DonGiat don = await TimDonAsync(maDon, TrangThaiDon.DaNhan, "bắt đầu giặt");
                don.TrangThai = TrangThaiDon.DangGiat;
                foreach (DoGiat mon in don.DoGiats)
                    mon.TrangThai = TrangThaiDo.DangGiat;
                await donGiatDao.UpdateAsync(don);
                return true;
            });
        }

        // Ghi 2 bảng: DoGiat, và DonGiat khi món cuối cùng đã xong.
        public Task<bool> HoanThanhDoAsync(string maDon, IReadOnlyCollection<string> dsMaDo)
        {
            if (dsMaDo.Count == 0)
                throw new ValidationException("Vui lòng chọn món đồ đã giặt xong.");

            return TrongTransactionAsync(async () =>
            {
                DonGiat don = await TimDonAsync(maDon, TrangThaiDon.DangGiat, "đánh dấu xong");
                foreach (DoGiat mon in don.DoGiats.Where(d => dsMaDo.Contains(d.MaDo)))
                    mon.TrangThai = TrangThaiDo.DaXong;

                bool xongHet = don.DoGiats.All(d => d.TrangThai == TrangThaiDo.DaXong);
                if (xongHet)
                    don.TrangThai = TrangThaiDon.SanSang;
                await donGiatDao.UpdateAsync(don);
                return xongHet;
            });
        }

        // Ghi 2 bảng: DonGiat, và PhieuThu loại Hoàn tiền nếu khách đã trả trước.
        public Task<decimal> HuyDonAsync(string maDon)
        {
            return TrongTransactionAsync(async () =>
            {
                DonGiat don = await TimDonAsync(maDon, TrangThaiDon.DaNhan, "hủy");
                decimal phaiHoan = don.DaThu;
                don.TrangThai = TrangThaiDon.DaHuy;
                await donGiatDao.UpdateAsync(don);
                await LapPhieuAsync(don.MaDon, LoaiPhieu.HoanTien, phaiHoan, HinhThucThanhToan.TienMat);
                return phaiHoan;
            });
        }

        // Ghi 3 bảng: PhieuThu, DonGiat, KhachHang (cộng điểm).
        public Task<int> TraDoAsync(string maDon, decimal soTienThu, HinhThucThanhToan hinhThuc)
        {
            return TrongTransactionAsync(async () =>
            {
                DonGiat don = await TimDonAsync(maDon, TrangThaiDon.SanSang, "trả đồ");
                if (soTienThu != don.ConLai)
                    throw new ValidationException($"Phải thu đủ số tiền còn lại là {don.ConLai:N0} đ trước khi trả đồ.");

                await LapPhieuAsync(don.MaDon, LoaiPhieu.Thu, soTienThu, hinhThuc);

                don.TrangThai = TrangThaiDon.DaTra;
                don.NgayTra = DateTime.Now;
                await donGiatDao.UpdateAsync(don);

                int diem = ChinhSachKhachHang.DiemDuocCong(don.TongTien);
                KhachHang khach = don.KhachHang!;
                khach.DiemTichLuy += diem;
                await khachHangDao.UpdateAsync(khach);
                return diem;
            });
        }

        // ---------------- Hàm phụ ----------------

        private async Task<T> TrongTransactionAsync<T>(Func<Task<T>> nghiepVu)
        {
            await database.BeginTransactionAsync();
            try
            {
                T ketQua = await nghiepVu();
                await database.CommitTransactionAsync();
                return ketQua;
            }
            catch
            {
                await database.RollbackTransactionAsync();
                throw;
            }
        }

        private async Task<DonGiat> TimDonAsync(string maDon, TrangThaiDon phaiLa, string hanhDong)
        {
            DonGiat don = await donGiatDao.GetDeCapNhatAsync(maDon)
                ?? throw new InvalidOperationException($"Không tìm thấy đơn {maDon}.");
            if (don.TrangThai != phaiLa)
                throw new InvalidOperationException(
                    $"Không thể {hanhDong}: đơn {maDon} đang ở trạng thái \"{don.TrangThai.TenHienThi()}\", " +
                    $"chỉ thực hiện được khi \"{phaiLa.TenHienThi()}\".");
            return don;
        }

        private async Task LapPhieuAsync(string maDon, LoaiPhieu loai, decimal soTien, HinhThucThanhToan hinhThuc)
        {
            if (soTien == 0)
                return;   // không phát sinh tiền thì không lập phiếu
            var phieu = new PhieuThu { MaDon = maDon, Loai = loai, SoTien = soTien, HinhThuc = hinhThuc, NgayLap = DateTime.Now };
            EntityValidator.ThrowIfInvalid(phieu);
            await phieuThuDao.AddAsync(phieu);
        }

        private async Task<string> SinhMaDonAsync(DateTime ngay)
        {
            string tienTo = $"DG{ngay:yyMMdd}-";
            string? maLonNhat = await donGiatDao.GetMaLonNhatAsync(tienTo);
            int so = maLonNhat == null ? 1 : int.Parse(maLonNhat[tienTo.Length..]) + 1;
            return $"{tienTo}{so:000}";
        }
    }
}
