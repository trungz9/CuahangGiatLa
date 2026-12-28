using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyGiatLa.DataAccess.Entities
{
    [Table("KhachHang")]
    [Index(nameof(SoDienThoai), IsUnique = true)]
    public class KhachHang
    {
        [Key]
        [Required(ErrorMessage = "Mã khách không được để trống.")]
        [StringLength(10, ErrorMessage = "Mã khách tối đa 10 ký tự.")]
        public string MaKhach { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên khách không được để trống.")]
        [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại không được để trống.")]
        [StringLength(10)]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.")]
        public string SoDienThoai { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Địa chỉ tối đa 200 ký tự.")]
        public string? DiaChi { get; set; }

        // Được cộng khi trả đồ, không nhập tay. Quy tắc ở Business/ChinhSachKhachHang.cs.
        public int DiemTichLuy { get; set; }

        public ICollection<DonGiat> DonGiats { get; set; } = new List<DonGiat>();
    }
}
