using System.Data;
using Microsoft.EntityFrameworkCore;

namespace QuanLyGiatLa.DataAccess.Implements
{
    public sealed class DataBaseDAO : IDataBaseDAO
    {
        private readonly GiatLaDbContext context;

        public DataBaseDAO(GiatLaDbContext context)
        {
            this.context = context;
        }

        public Task MigrateAsync() => context.Database.MigrateAsync();

        // Serializable: hai máy cùng lập đơn hoặc cùng trả một đơn thì không thể cùng thành công trên dữ liệu cũ.
        public async Task BeginTransactionAsync()
        {
            context.ChangeTracker.Clear();
            await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        }

        public async Task CommitTransactionAsync()
        {
            await context.Database.CommitTransactionAsync();
            context.ChangeTracker.Clear();
        }

        public async Task RollbackTransactionAsync()
        {
            context.ChangeTracker.Clear();
            // Transaction có thể đã bị SQL Server hủy (ví dụ deadlock); khi đó không cần rollback nữa.
            if (context.Database.CurrentTransaction != null)
                await context.Database.RollbackTransactionAsync();
        }
    }
}
