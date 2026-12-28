using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyGiatLa.DataAccess.Entities
{
    [Table("NhanVien")]
    public class NhanVien
    {
        [Key]
        [Required(ErrorMessage = "Mã nhân viên không được để trống.")]
        [StringLength(10, ErrorMessage = "Mã nhân viên tối đa 10 ký tự.")]
        public string MaNhanVien { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên nhân viên không được để trống.")]
        [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại không được để trống.")]
        [StringLength(10)]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.")]
        public string SoDienThoai { get; set; } = string.Empty;

        [Column(TypeName = "date")]
        public DateTime NgayVaoLam { get; set; }

        // Nhân viên đã lập đơn thì không xóa được, chỉ chuyển sang nghỉ làm.
        public bool DangLam { get; set; } = true;

        public ICollection<DonGiat> DonGiats { get; set; } = new List<DonGiat>();
    }
}
