namespace QuanLyGiatLa.DataAccess
{
    // Các thao tác giống nhau của mọi DAO có khóa chính kiểu chuỗi.
    public interface IBaseDAO<T> where T : class
    {
        // Trả entity đang được EF theo dõi: sửa thuộc tính rồi gọi UpdateAsync.
        Task<T?> GetByIdAsync(string ma);
        Task<bool> ExistsAsync(string ma);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
    }
}
