using System.ComponentModel.DataAnnotations;

namespace QuanLyGiatLa.DataAccess.Utilities
{
    // Kiểm tra Data Annotations ([Required], [Range], [StringLength]...) trên entity.
    // Business gọi trước khi yêu cầu DAO lưu.
    public static class EntityValidator
    {
        public static void ThrowIfInvalid(object entity)
        {
            var errors = new List<ValidationResult>();
            if (!Validator.TryValidateObject(entity, new ValidationContext(entity), errors, validateAllProperties: true))
                throw new ValidationException(string.Join("\n", errors.Select(e => e.ErrorMessage)));
        }
    }
}
