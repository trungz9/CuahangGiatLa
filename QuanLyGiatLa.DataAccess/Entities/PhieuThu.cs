using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyGiatLa.DataAccess.Entities
{
    [Table("PhieuThu")]
    public class PhieuThu
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaPhieu { get; set; }

        [Required]
        [StringLength(20)]
        public string MaDon { get; set; } = string.Empty;

        public LoaiPhieu Loai { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(1, 1_000_000_000_000, ErrorMessage = "Số tiền trên phiếu phải lớn hơn 0.")]
        public decimal SoTien { get; set; }

        public HinhThucThanhToan HinhThuc { get; set; }

        public DateTime NgayLap { get; set; }

        [ForeignKey(nameof(MaDon))]
        public DonGiat? DonGiat { get; set; }
    }
}
