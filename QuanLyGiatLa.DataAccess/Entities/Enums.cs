using System.ComponentModel.DataAnnotations;

namespace QuanLyGiatLa.DataAccess.Entities
{
    // [Display] là tên hiện trên giao diện và trong file Excel, đọc bằng TenHienThi() (Utilities/EnumTienIch.cs).

    public enum DonViTinh
    {
        [Display(Name = "Kg")] Kg = 0,
        [Display(Name = "Cái")] Cai = 1,
        [Display(Name = "Bộ")] Bo = 2,
        [Display(Name = "Đôi")] Doi = 3
    }

    public enum TrangThaiDon
    {
        [Display(Name = "Đã nhận")] DaNhan = 0,
        [Display(Name = "Đang giặt")] DangGiat = 1,
        [Display(Name = "Sẵn sàng trả")] SanSang = 2,
        [Display(Name = "Đã trả")] DaTra = 3,
        [Display(Name = "Đã hủy")] DaHuy = 4
    }

    public enum TrangThaiDo
    {
        [Display(Name = "Chờ giặt")] ChoGiat = 0,
        [Display(Name = "Đang giặt")] DangGiat = 1,
        [Display(Name = "Đã xong")] DaXong = 2
    }

    public enum LoaiPhieu
    {
        [Display(Name = "Thu")] Thu = 0,
        [Display(Name = "Hoàn tiền")] HoanTien = 1
    }

    public enum HinhThucThanhToan
    {
        [Display(Name = "Tiền mặt")] TienMat = 0,
        [Display(Name = "Chuyển khoản")] ChuyenKhoan = 1
    }
}
