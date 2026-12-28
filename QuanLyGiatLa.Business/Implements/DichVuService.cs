using QuanLyGiatLa.DataAccess;
using QuanLyGiatLa.DataAccess.Entities;
using QuanLyGiatLa.DataAccess.Utilities;

namespace QuanLyGiatLa.Business.Implements
{
    public sealed class DichVuService : IDichVuService
    {
        private readonly IDichVuDAO dichVuDao;
        private readonly ILoaiDichVuDAO loaiDichVuDao;

        public DichVuService(IDichVuDAO dichVuDao, ILoaiDichVuDAO loaiDichVuDao)
        {
            this.dichVuDao = dichVuDao;
            this.loaiDichVuDao = loaiDichVuDao;
        }

        public Task<List<DichVu>> SearchAsync(string? tuKhoa = null, string? maLoai = null)
            => dichVuDao.SearchAsync(tuKhoa?.Trim(), maLoai);

        public async Task ThemAsync(DichVu dichVu)
        {
            await ChuanHoaVaKiemTraAsync(dichVu);
            if (await dichVuDao.ExistsAsync(dichVu.MaDichVu))
                throw new InvalidOperationException($"Mã dịch vụ {dichVu.MaDichVu} đã tồn tại.");
            await dichVuDao.AddAsync(dichVu);
        }

        public async Task SuaAsync(DichVu dichVu)
        {
            await ChuanHoaVaKiemTraAsync(dichVu);
            DichVu hienTai = await TimAsync(dichVu.MaDichVu);
            hienTai.TenDichVu = dichVu.TenDichVu;
            hienTai.DonViTinh = dichVu.DonViTinh;
            hienTai.DonGia = dichVu.DonGia;
            hienTai.SoGioXuLy = dichVu.SoGioXuLy;
            hienTai.MaLoai = dichVu.MaLoai;
            await dichVuDao.UpdateAsync(hienTai);
        }

        public async Task XoaAsync(string maDichVu)
        {
            DichVu dichVu = await TimAsync(maDichVu);
            if (await dichVuDao.CoTrongDonAsync(dichVu.MaDichVu))
                throw new InvalidOperationException($"Không xóa được: dịch vụ \"{dichVu.TenDichVu}\" đã có trong đơn giặt.");
            await dichVuDao.DeleteAsync(dichVu);
        }

        private async Task<DichVu> TimAsync(string maDichVu)
        {
            return await dichVuDao.GetByIdAsync(ChuoiTienIch.ChuanHoaMa(maDichVu))
                ?? throw new InvalidOperationException("Không tìm thấy dịch vụ, có thể đã bị xóa.");
        }

        private async Task ChuanHoaVaKiemTraAsync(DichVu dichVu)
        {
            dichVu.MaDichVu = ChuoiTienIch.ChuanHoaMa(dichVu.MaDichVu);
            dichVu.TenDichVu = ChuoiTienIch.ChuanHoa(dichVu.TenDichVu);
            dichVu.MaLoai = ChuoiTienIch.ChuanHoaMa(dichVu.MaLoai);
            EntityValidator.ThrowIfInvalid(dichVu);
            if (!await loaiDichVuDao.ExistsAsync(dichVu.MaLoai))
                throw new InvalidOperationException($"Loại dịch vụ {dichVu.MaLoai} không tồn tại.");
        }
    }
}
