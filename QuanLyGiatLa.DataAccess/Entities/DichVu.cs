using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyGiatLa.DataAccess.Entities
{
    [Table("DichVu")]
    public class DichVu
    {
        [Key]
        [Required(ErrorMessage = "Mã dịch vụ không được để trống.")]
        [StringLength(20, ErrorMessage = "Mã dịch vụ tối đa 20 ký tự.")]
        public string MaDichVu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên dịch vụ không được để trống.")]
        [StringLength(150, ErrorMessage = "Tên dịch vụ tối đa 150 ký tự.")]
        public string TenDichVu { get; set; } = string.Empty;

        public DonViTinh DonViTinh { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(1, 1_000_000_000, ErrorMessage = "Đơn giá phải lớn hơn 0.")]
        public decimal DonGia { get; set; }

        // Số giờ tối thiểu để làm xong, dùng để kiểm tra ngày hẹn trả.
        [Range(1, 720, ErrorMessage = "Số giờ xử lý phải là số nguyên từ 1 đến 720.")]
        public int SoGioXuLy { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn loại dịch vụ.")]
        [StringLength(10)]
        public string MaLoai { get; set; } = string.Empty;

        [ForeignKey(nameof(MaLoai))]
        public LoaiDichVu? LoaiDichVu { get; set; }

        public ICollection<ChiTietDon> ChiTietDons { get; set; } = new List<ChiTietDon>();
    }
}
