using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyGiatLa.DataAccess.Entities
{
    // Mỗi dịch vụ xuất hiện tối đa một lần trong một đơn (khóa chính kép).
    [Table("ChiTietDon")]
    [PrimaryKey(nameof(MaDon), nameof(MaDichVu))]
    public class ChiTietDon
    {
        [StringLength(20)]
        public string MaDon { get; set; } = string.Empty;

        [StringLength(20)]
        public string MaDichVu { get; set; } = string.Empty;

        [Column(TypeName = "decimal(9,2)")]
        [Range(0.1, 10_000, ErrorMessage = "Số lượng phải lớn hơn 0.")]
        public decimal SoLuong { get; set; }

        // Giá tại thời điểm nhận đồ: đổi giá dịch vụ sau này không làm thay đổi đơn cũ.
        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThanhTien { get; set; }

        [ForeignKey(nameof(MaDon))]
        public DonGiat? DonGiat { get; set; }

        [ForeignKey(nameof(MaDichVu))]
        public DichVu? DichVu { get; set; }
    }
}
