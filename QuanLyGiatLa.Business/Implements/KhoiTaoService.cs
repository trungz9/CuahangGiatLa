using QuanLyGiatLa.DataAccess;

namespace QuanLyGiatLa.Business.Implements
{
    public sealed class KhoiTaoService : IKhoiTaoService
    {
        private readonly IDataBaseDAO database;

        public KhoiTaoService(IDataBaseDAO database)
        {
            this.database = database;
        }

        public Task KhoiTaoAsync() => database.MigrateAsync();
    }
}
