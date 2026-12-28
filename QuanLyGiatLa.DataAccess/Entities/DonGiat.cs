using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyGiatLa.DataAccess.Entities
{
    [Table("DonGiat")]
    public class DonGiat
    {
        // Tự sinh theo quy tắc DG + yyMMdd + "-" + số thứ tự trong ngày, ví dụ DG261226-001.
        [Key]
        [Required]
        [StringLength(20)]
        public string MaDon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn khách hàng.")]
        [StringLength(10)]
        public string MaKhach { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn nhân viên nhận đồ.")]
        [StringLength(10)]
        public string MaNhanVien { get; set; } = string.Empty;

        public DateTime NgayNhan { get; set; }

        public DateTime NgayHenTra { get; set; }

        public DateTime? NgayTra { get; set; }

        public TrangThaiDon TrangThai { get; set; } = TrangThaiDon.DaNhan;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TienDichVu { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiamGia { get; set; }

        // TongTien = TienDichVu - GiamGia
        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        [StringLength(200, ErrorMessage = "Ghi chú tối đa 200 ký tự.")]
        public string? GhiChu { get; set; }

        [ForeignKey(nameof(MaKhach))]
        public KhachHang? KhachHang { get; set; }

        [ForeignKey(nameof(MaNhanVien))]
        public NhanVien? NhanVien { get; set; }

        public ICollection<ChiTietDon> ChiTietDons { get; set; } = new List<ChiTietDon>();
        public ICollection<DoGiat> DoGiats { get; set; } = new List<DoGiat>();
        public ICollection<PhieuThu> PhieuThus { get; set; } = new List<PhieuThu>();

        // Tính từ các phiếu thu, chỉ đúng khi đã Include(PhieuThus).
        [NotMapped]
        public decimal DaThu => PhieuThus.Sum(p => p.Loai == LoaiPhieu.Thu ? p.SoTien : -p.SoTien);

        [NotMapped]
        public decimal ConLai => TrangThai == TrangThaiDon.DaHuy ? 0 : TongTien - DaThu;
    }
}
