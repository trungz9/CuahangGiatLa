namespace QuanLyGiatLa.Business
{
    public interface IDichVuExcelService
    {
        // Trả về số dịch vụ đã xuất.
        Task<int> XuatAsync(string duongDan);

        // Mã chưa có thì thêm, mã đã có thì cập nhật. Có một dòng lỗi thì không lưu dòng nào.
        Task<KetQuaNhapExcel> NhapAsync(string duongDan);
    }

    public sealed record KetQuaNhapExcel(int SoThem, int SoCapNhat);
}
