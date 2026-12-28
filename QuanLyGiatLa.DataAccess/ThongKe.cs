namespace QuanLyGiatLa.DataAccess
{
    // Kết quả truy vấn thống kê (không phải bảng trong CSDL).
    public sealed record DoanhThuNgay(DateTime Ngay, decimal Thu, decimal Hoan)
    {
        public decimal ThucThu => Thu - Hoan;
    }

    public sealed record DoanhThuDichVu(string TenLoai, string TenDichVu, int SoDon, decimal SoLuong, decimal ThanhTien);
}
