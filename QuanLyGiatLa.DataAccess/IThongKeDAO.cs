namespace QuanLyGiatLa.DataAccess
{
    public interface IThongKeDAO
    {
        // Khoảng thời gian nửa mở: tuNgay <= thời điểm < denTruoc.
        Task<List<DoanhThuNgay>> DoanhThuTheoNgayAsync(DateTime tuNgay, DateTime denTruoc);
        Task<List<DoanhThuDichVu>> DoanhThuTheoDichVuAsync(DateTime tuNgay, DateTime denTruoc);
    }
}
