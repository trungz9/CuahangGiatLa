using QuanLyGiatLa.DataAccess;
using QuanLyGiatLa.DataAccess.Entities;
using QuanLyGiatLa.DataAccess.Utilities;

namespace QuanLyGiatLa.Business.Implements
{
    public sealed class LoaiDichVuService : ILoaiDichVuService
    {
        private readonly ILoaiDichVuDAO loaiDichVuDao;

        public LoaiDichVuService(ILoaiDichVuDAO loaiDichVuDao)
        {
            this.loaiDichVuDao = loaiDichVuDao;
        }

        public Task<List<LoaiDichVu>> SearchAsync(string? tuKhoa = null) => loaiDichVuDao.SearchAsync(tuKhoa?.Trim());

        public async Task ThemAsync(LoaiDichVu loai)
        {
            ChuanHoaVaKiemTra(loai);
            if (await loaiDichVuDao.ExistsAsync(loai.MaLoai))
                throw new InvalidOperationException($"Mã loại {loai.MaLoai} đã tồn tại.");
            await loaiDichVuDao.AddAsync(loai);
        }

        public async Task SuaAsync(LoaiDichVu loai)
        {
            ChuanHoaVaKiemTra(loai);
            LoaiDichVu hienTai = await TimAsync(loai.MaLoai);
            hienTai.TenLoai = loai.TenLoai;
            await loaiDichVuDao.UpdateAsync(hienTai);
        }

        public async Task XoaAsync(string maLoai)
        {
            LoaiDichVu loai = await TimAsync(maLoai);
            if (await loaiDichVuDao.CoDichVuAsync(loai.MaLoai))
                throw new InvalidOperationException($"Không xóa được: loại \"{loai.TenLoai}\" đang có dịch vụ.");
            await loaiDichVuDao.DeleteAsync(loai);
        }

        private async Task<LoaiDichVu> TimAsync(string maLoai)
        {
            return await loaiDichVuDao.GetByIdAsync(ChuoiTienIch.ChuanHoaMa(maLoai))
                ?? throw new InvalidOperationException("Không tìm thấy loại dịch vụ, có thể đã bị xóa.");
        }

        private static void ChuanHoaVaKiemTra(LoaiDichVu loai)
        {
            loai.MaLoai = ChuoiTienIch.ChuanHoaMa(loai.MaLoai);
            loai.TenLoai = ChuoiTienIch.ChuanHoa(loai.TenLoai);
            EntityValidator.ThrowIfInvalid(loai);
        }
    }
}
