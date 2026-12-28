using Microsoft.EntityFrameworkCore;

namespace QuanLyGiatLa.DataAccess.Implements
{
    public abstract class BaseDAO<T> : IBaseDAO<T> where T : class
    {
        protected readonly GiatLaDbContext context;

        protected BaseDAO(GiatLaDbContext context)
        {
            this.context = context;
        }

        public async Task<T?> GetByIdAsync(string ma)
        {
            // Ngoài transaction, luôn đọc lại từ CSDL thay vì dùng bản cũ mà context còn giữ.
            if (context.Database.CurrentTransaction == null)
                context.ChangeTracker.Clear();
            return await context.Set<T>().FindAsync(ma);
        }

        public async Task<bool> ExistsAsync(string ma)
        {
            return await GetByIdAsync(ma) != null;
        }

        public async Task AddAsync(T entity)
        {
            context.Set<T>().Add(entity);
            await context.LuuAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            if (context.Entry(entity).State == EntityState.Detached)
                context.Set<T>().Update(entity);
            await context.LuuAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            context.Set<T>().Remove(entity);
            await context.LuuAsync();
        }
    }
}
