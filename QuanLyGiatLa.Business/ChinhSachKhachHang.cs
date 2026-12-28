namespace QuanLyGiatLa.Business
{
    // Quy tắc tích điểm và giảm giá, gom một chỗ để dễ sửa.
    public static class ChinhSachKhachHang
    {
        public const decimal TienMoiDiem = 10_000m;

        // Từ 100 điểm giảm 5%, từ 300 điểm giảm 10%.
        public static decimal TyLeGiam(int diemTichLuy) => diemTichLuy switch
        {
            >= 300 => 0.10m,
            >= 100 => 0.05m,
            _ => 0m
        };

        public static int DiemDuocCong(decimal tongTien) => (int)Math.Floor(tongTien / TienMoiDiem);

        public static TienDon TinhTien(IEnumerable<decimal> thanhTien, int diemTichLuy)
        {
            decimal tienDichVu = thanhTien.Sum();
            decimal giamGia = LamTron(tienDichVu * TyLeGiam(diemTichLuy));
            return new TienDon(tienDichVu, giamGia, tienDichVu - giamGia);
        }

        // Làm tròn tới đồng.
        public static decimal LamTron(decimal soTien) => Math.Round(soTien, 0, MidpointRounding.AwayFromZero);
    }

    public sealed record TienDon(decimal TienDichVu, decimal GiamGia, decimal TongTien);
}
