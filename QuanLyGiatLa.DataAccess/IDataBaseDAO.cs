namespace QuanLyGiatLa.DataAccess
{
    // Tạo CSDL và điều khiển transaction. Business dùng interface này để gộp nhiều DAO vào một transaction.
    public interface IDataBaseDAO
    {
        Task MigrateAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
