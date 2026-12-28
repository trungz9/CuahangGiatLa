namespace QuanLyGiatLa.Business
{
    public interface IKhoiTaoService
    {
        // Áp dụng migration còn thiếu và nạp dữ liệu mẫu nếu CSDL trống.
        Task KhoiTaoAsync();
    }
}
