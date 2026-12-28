using System.ComponentModel.DataAnnotations;
using QuanLyGiatLa.DataAccess;
using QuanLyGiatLa.DataAccess.Entities;
using QuanLyGiatLa.DataAccess.Utilities;

namespace QuanLyGiatLa.Business.Implements
{
    public sealed class NhanVienService : INhanVienService
    {
        private readonly INhanVienDAO nhanVienDao;

        public NhanVienService(INhanVienDAO nhanVienDao)
        {
            this.nhanVienDao = nhanVienDao;
        }

        public Task<List<NhanVien>> SearchAsync(string? tuKhoa = null, bool chiDangLam = false)
            => nhanVienDao.SearchAsync(tuKhoa?.Trim(), chiDangLam);

        public async Task ThemAsync(NhanVien nhanVien)
        {
            ChuanHoaVaKiemTra(nhanVien);
            if (await nhanVienDao.ExistsAsync(nhanVien.MaNhanVien))
                throw new InvalidOperationException($"Mã nhân viên {nhanVien.MaNhanVien} đã tồn tại.");
            await nhanVienDao.AddAsync(nhanVien);
        }

        public async Task SuaAsync(NhanVien nhanVien)
        {
            ChuanHoaVaKiemTra(nhanVien);
            NhanVien hienTai = await TimAsync(nhanVien.MaNhanVien);
            hienTai.HoTen = nhanVien.HoTen;
            hienTai.SoDienThoai = nhanVien.SoDienThoai;
            hienTai.NgayVaoLam = nhanVien.NgayVaoLam;
            hienTai.DangLam = nhanVien.DangLam;
            await nhanVienDao.UpdateAsync(hienTai);
        }

        public async Task XoaAsync(string maNhanVien)
        {
            NhanVien nhanVien = await TimAsync(maNhanVien);
            if (await nhanVienDao.CoDonAsync(nhanVien.MaNhanVien))
                throw new InvalidOperationException(
                    $"Không xóa được: nhân viên \"{nhanVien.HoTen}\" đã lập đơn giặt. Hãy bỏ chọn \"Đang làm\" nếu đã nghỉ.");
            await nhanVienDao.DeleteAsync(nhanVien);
        }

        private async Task<NhanVien> TimAsync(string maNhanVien)
        {
            return await nhanVienDao.GetByIdAsync(ChuoiTienIch.ChuanHoaMa(maNhanVien))
                ?? throw new InvalidOperationException("Không tìm thấy nhân viên, có thể đã bị xóa.");
        }

        private static void ChuanHoaVaKiemTra(NhanVien nhanVien)
        {
            nhanVien.MaNhanVien = ChuoiTienIch.ChuanHoaMa(nhanVien.MaNhanVien);
            nhanVien.HoTen = ChuoiTienIch.ChuanHoa(nhanVien.HoTen);
            nhanVien.SoDienThoai = ChuoiTienIch.ChuanHoa(nhanVien.SoDienThoai);
            nhanVien.NgayVaoLam = nhanVien.NgayVaoLam.Date;
            EntityValidator.ThrowIfInvalid(nhanVien);
            if (nhanVien.NgayVaoLam > DateTime.Today)
                throw new ValidationException("Ngày vào làm không được lớn hơn ngày hiện tại.");
        }
    }
}
