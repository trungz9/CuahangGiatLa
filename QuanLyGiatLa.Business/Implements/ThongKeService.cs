using System.ComponentModel.DataAnnotations;
using QuanLyGiatLa.DataAccess;

namespace QuanLyGiatLa.Business.Implements
{
    public sealed class ThongKeService : IThongKeService
    {
        private readonly IThongKeDAO thongKeDao;

        public ThongKeService(IThongKeDAO thongKeDao)
        {
            this.thongKeDao = thongKeDao;
        }

        public Task<List<DoanhThuNgay>> DoanhThuTheoNgayAsync(DateTime tuNgay, DateTime denNgay)
        {
            KiemTra(tuNgay, denNgay);
            return thongKeDao.DoanhThuTheoNgayAsync(tuNgay.Date, denNgay.Date.AddDays(1));
        }

        public Task<List<DoanhThuDichVu>> DoanhThuTheoDichVuAsync(DateTime tuNgay, DateTime denNgay)
        {
            KiemTra(tuNgay, denNgay);
            return thongKeDao.DoanhThuTheoDichVuAsync(tuNgay.Date, denNgay.Date.AddDays(1));
        }

        private static void KiemTra(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay.Date > denNgay.Date)
                throw new ValidationException("\"Từ ngày\" không được lớn hơn \"Đến ngày\".");
        }
    }
}
