using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyGiatLa.DataAccess.Entities
{
    // Từng món đồ khách gửi. Mã đồ dùng để gắn thẻ lên món đồ, tránh trả nhầm.
    [Table("DoGiat")]
    public class DoGiat
    {
        // Quy tắc: Mã đơn + "." + số thứ tự 2 chữ số, ví dụ DG261226-001.01.
        [Key]
        [Required]
        [StringLength(25)]
        public string MaDo { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string MaDon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mô tả món đồ không được để trống.")]
        [StringLength(100, ErrorMessage = "Mô tả món đồ tối đa 100 ký tự.")]
        public string MoTa { get; set; } = string.Empty;

        // Tình trạng lúc nhận (ố, rách, thiếu cúc...) để đối chiếu khi trả.
        [StringLength(100, ErrorMessage = "Tình trạng tối đa 100 ký tự.")]
        public string? TinhTrang { get; set; }

        public TrangThaiDo TrangThai { get; set; } = TrangThaiDo.ChoGiat;

        [ForeignKey(nameof(MaDon))]
        public DonGiat? DonGiat { get; set; }
    }
}
