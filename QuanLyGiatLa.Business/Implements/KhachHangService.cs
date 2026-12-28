using QuanLyGiatLa.DataAccess;
using QuanLyGiatLa.DataAccess.Entities;
using QuanLyGiatLa.DataAccess.Utilities;

namespace QuanLyGiatLa.Business.Implements
{
    public sealed class KhachHangService : IKhachHangService
    {
        private readonly IKhachHangDAO khachHangDao;

        public KhachHangService(IKhachHangDAO khachHangDao)
        {
            this.khachHangDao = khachHangDao;
        }

        public Task<List<KhachHang>> SearchAsync(string? tuKhoa = null) => khachHangDao.SearchAsync(tuKhoa?.Trim());

        public async Task ThemAsync(KhachHang khach)
        {
            await ChuanHoaVaKiemTraAsync(khach);
            if (await khachHangDao.ExistsAsync(khach.MaKhach))
                throw new InvalidOperationException($"Mã khách {khach.MaKhach} đã tồn tại.");
            khach.DiemTichLuy = 0;   // khách mới luôn bắt đầu từ 0 điểm
            await khachHangDao.AddAsync(khach);
        }

        public async Task SuaAsync(KhachHang khach)
        {
            await ChuanHoaVaKiemTraAsync(khach);
            KhachHang hienTai = await TimAsync(khach.MaKhach);
            hienTai.HoTen = khach.HoTen;
            hienTai.SoDienThoai = khach.SoDienThoai;
            hienTai.DiaChi = khach.DiaChi;
            await khachHangDao.UpdateAsync(hienTai);
        }

        public async Task XoaAsync(string maKhach)
        {
            KhachHang khach = await TimAsync(maKhach);
            if (await khachHangDao.CoDonAsync(khach.MaKhach))
                throw new InvalidOperationException($"Không xóa được: khách \"{khach.HoTen}\" đã có đơn giặt.");
            await khachHangDao.DeleteAsync(khach);
        }

        private async Task<KhachHang> TimAsync(string maKhach)
        {
            return await khachHangDao.GetByIdAsync(ChuoiTienIch.ChuanHoaMa(maKhach))
                ?? throw new InvalidOperationException("Không tìm thấy khách hàng, có thể đã bị xóa.");
        }

        private async Task ChuanHoaVaKiemTraAsync(KhachHang khach)
        {
            khach.MaKhach = ChuoiTienIch.ChuanHoaMa(khach.MaKhach);
            khach.HoTen = ChuoiTienIch.ChuanHoa(khach.HoTen);
            khach.SoDienThoai = ChuoiTienIch.ChuanHoa(khach.SoDienThoai);
            khach.DiaChi = ChuoiTienIch.ChuanHoaTuyChon(khach.DiaChi);
            EntityValidator.ThrowIfInvalid(khach);
            if (await khachHangDao.TrungSoDienThoaiAsync(khach.SoDienThoai, khach.MaKhach))
                throw new InvalidOperationException($"Số điện thoại {khach.SoDienThoai} đã thuộc về khách khác.");
        }
    }
}
