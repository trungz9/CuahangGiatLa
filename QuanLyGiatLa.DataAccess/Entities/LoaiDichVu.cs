using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyGiatLa.DataAccess.Entities
{
    [Table("LoaiDichVu")]
    public class LoaiDichVu
    {
        [Key]
        [Required(ErrorMessage = "Mã loại không được để trống.")]
        [StringLength(10, ErrorMessage = "Mã loại tối đa 10 ký tự.")]
        public string MaLoai { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên loại không được để trống.")]
        [StringLength(100, ErrorMessage = "Tên loại tối đa 100 ký tự.")]
        public string TenLoai { get; set; } = string.Empty;

        public ICollection<DichVu> DichVus { get; set; } = new List<DichVu>();
    }
}
