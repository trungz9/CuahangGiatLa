using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.DataAccess
{
    public interface IPhieuThuDAO
    {
        Task AddAsync(PhieuThu phieuThu);
    }
}
