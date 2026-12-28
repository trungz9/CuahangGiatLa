using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace QuanLyGiatLa.DataAccess.Utilities
{
    public static class EnumTienIch
    {
        // Lấy tên tiếng Việt khai báo trong [Display(Name = "...")].
        public static string TenHienThi(this Enum giaTri)
        {
            return giaTri.GetType().GetField(giaTri.ToString())
                ?.GetCustomAttribute<DisplayAttribute>()?.Name ?? giaTri.ToString();
        }
    }
}
