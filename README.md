# Quản lý cửa hàng giặt là

Ứng dụng C# Windows Forms (.NET 10), mô hình three-layer, EF Core Code First + SQL Server LocalDB, dependency injection, async/await, transaction.

## Chạy

Mở `QuanLyGiatLa.slnx` bằng Visual Studio 2026, đặt `QuanLyGiatLa.View` làm Startup Project, nhấn F5.
Lần chạy đầu ứng dụng tự áp dụng migration để tạo CSDL `QuanLyGiatLa_DB` và nạp dữ liệu mẫu.

- Tạo CSDL bằng tay: Package Manager Console, Default project = `QuanLyGiatLa.DataAccess`, gõ `Update-Database`.
- Máy không có LocalDB: sửa `Server=` trong `QuanLyGiatLa.View/App.config`.
- Mã sinh viên, họ tên trên tiêu đề form: sửa trong `appSettings` của cùng file.

## Yêu cầu chức năng

- Khi cửa hàng bắt đầu hoạt động hoặc mở thêm nhóm dịch vụ mới, nhân viên nhập loại dịch vụ; sai sót có thể sửa, xóa, tìm kiếm (để xóa được, loại chưa có dịch vụ nào) => **Quản lý loại dịch vụ**
- Khi có dịch vụ mới hoặc đổi giá, nhân viên nhập, sửa, xóa dịch vụ (để xóa được, dịch vụ chưa có trong đơn nào). Có thể nhập hoặc xuất dịch vụ bằng file Excel => **Quản lý dịch vụ**
- Khi khách gửi đồ lần đầu, nhân viên đăng ký thông tin khách; mỗi số điện thoại chỉ thuộc một khách (để xóa được, khách chưa có đơn nào) => **Quản lý khách hàng**
- Khi có nhân viên mới hoặc nghỉ việc, cập nhật danh sách; nhân viên đã lập đơn thì không xóa mà bỏ chọn "Đang làm" => **Quản lý nhân viên**
- Khi khách mang đồ tới, nhân viên chọn dịch vụ, ghi từng món đồ và tình trạng, hẹn ngày trả, có thể thu trước một phần. Mã đơn là `DG + ngày + số thứ tự`, mã thẻ gắn đồ là `Mã đơn.Số thứ tự (2 chữ số)` => **Nhận đồ, lập đơn**
- Khi giặt, nhân viên chuyển đơn sang đang giặt và đánh dấu từng món đã xong; món cuối xong thì đơn tự chuyển sang sẵn sàng trả. Đơn chưa giặt có thể hủy và hoàn tiền trả trước => **Theo dõi và xử lý đơn**
- Khi khách tới lấy, nhân viên đối chiếu mã thẻ, thu đủ tiền còn lại rồi trả đồ; khách được cộng 1 điểm cho mỗi 10.000 đ. Từ 100 điểm giảm 5%, từ 300 điểm giảm 10% cho đơn sau => **Trả đồ và thu tiền**
- Cuối ngày hoặc cuối tháng, chủ cửa hàng xem tiền thu theo ngày và giá trị theo dịch vụ => **Thống kê doanh thu**

## Cấu trúc

```
QuanLyGiatLa.View         GUI: Forms/, App.config, Program.cs (đăng ký DI), FormCoBan, Ui
   -> QuanLyGiatLa.Business     I...Service, Implements/: kiểm tra dữ liệu, quy tắc nghiệp vụ, transaction
        -> QuanLyGiatLa.DataAccess   I...DAO, Implements/, Entities/, Migrations/, Utilities/, GiatLaDbContext
```

Quan hệ: LoaiDichVu 1–n DichVu; KhachHang 1–n DonGiat; NhanVien 1–n DonGiat; DonGiat 1–n ChiTietDon, DoGiat, PhieuThu; DichVu 1–n ChiTietDon.

## Yêu cầu kỹ thuật nằm ở đâu

| Yêu cầu | Vị trí |
| --- | --- |
| Three-layer | 3 project; form chỉ gọi `I...Service`, service chỉ gọi `I...DAO` |
| Bất đồng bộ | Mọi thao tác CSDL trả `Task`, tên kết thúc bằng `Async`; form chạy qua `FormCoBan.ChayAsync` |
| Transaction | `IDataBaseDAO` (Begin/Commit/Rollback), dùng ở `DonGiatService.TrongTransactionAsync` và `DichVuExcelService.NhapAsync` |
| Dữ liệu nhiều bảng | `LapDonAsync`: DonGiat, ChiTietDon, DoGiat, PhieuThu. `TraDoAsync`: PhieuThu, DonGiat, KhachHang. `ThongKeDAO`: nối 4 bảng |
| Dependency injection | `Program.TaoServices`, `AddBusiness`, `AddDataAccess`; nhận qua constructor |
| Code First, Data Annotations | `Entities/`, `Migrations/` |

## Luồng "Lập đơn"

1. `frmNhanDo.btnLapDon_Click` gom dữ liệu thành `YeuCauLapDon`, gọi `donGiatService.LapDonAsync`.
2. `DonGiatService` kiểm tra đầu vào, mở transaction, đọc khách/nhân viên/giá dịch vụ qua các DAO, sinh mã đơn, tính tiền.
3. `DonGiatDAO.AddAsync` ghi DonGiat, ChiTietDon, DoGiat; `PhieuThuDAO.AddAsync` ghi tiền trả trước.
4. Thành công thì commit; lỗi ở bất kỳ bước nào thì rollback toàn bộ và form hiện thông báo lỗi.

Các DAO trong cùng một form dùng chung một `GiatLaDbContext` (đăng ký Scoped) nên nằm chung một transaction.
