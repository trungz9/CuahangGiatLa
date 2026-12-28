using QuanLyGiatLa.DataAccess;

namespace QuanLyGiatLa.Business
{
    public interface IThongKeService
    {
        Task<List<DoanhThuNgay>> DoanhThuTheoNgayAsync(DateTime tuNgay, DateTime denNgay);
        Task<List<DoanhThuDichVu>> DoanhThuTheoDichVuAsync(DateTime tuNgay, DateTime denNgay);
    }
}
