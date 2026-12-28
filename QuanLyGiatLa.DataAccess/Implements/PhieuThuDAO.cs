using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.DataAccess.Implements
{
    public sealed class PhieuThuDAO : IPhieuThuDAO
    {
        private readonly GiatLaDbContext context;

        public PhieuThuDAO(GiatLaDbContext context)
        {
            this.context = context;
        }

        public async Task AddAsync(PhieuThu phieuThu)
        {
            context.PhieuThus.Add(phieuThu);
            await context.LuuAsync();
        }
    }
}
