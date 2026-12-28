namespace QuanLyGiatLa.DataAccess.Implements
{
    internal static class DbContextExtensions
    {
        // Lưu xuống CSDL. Khi lưu lỗi, hoặc khi không nằm trong transaction, bỏ các entity đang theo dõi
        // để thao tác sau luôn đọc dữ liệu mới và không ghi lại dữ liệu lỗi.
        public static async Task LuuAsync(this GiatLaDbContext context)
        {
            try
            {
                await context.SaveChangesAsync();
            }
            catch
            {
                context.ChangeTracker.Clear();
                throw;
            }

            if (context.Database.CurrentTransaction == null)
                context.ChangeTracker.Clear();
        }
    }
}
