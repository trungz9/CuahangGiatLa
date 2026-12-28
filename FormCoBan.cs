using System.ComponentModel;
using System.Configuration;

namespace QuanLyGiatLa.View
{
    // Lớp cha của mọi form: chạy thao tác bất đồng bộ, bắt lỗi chung và xác nhận khi thoát.
    [DesignerCategory("Code")]
    public class FormCoBan : Form
    {
        // DbContext không cho chạy hai truy vấn cùng lúc, nên các thao tác trên một form phải lần lượt.
        private readonly SemaphoreSlim khoa = new SemaphoreSlim(1, 1);

        private bool DangThietKe => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        // Mọi sự kiện gọi Business đều đi qua đây. Lỗi từ Business/DataAccess hiện lên MessageBox;
        // vì lỗi làm dừng thaoTac nên dòng thông báo thành công phía sau không bao giờ chạy khi lưu thất bại.
        protected async Task ChayAsync(Func<Task> thaoTac)
        {
            await khoa.WaitAsync();
            UseWaitCursor = true;
            try
            {
                await thaoTac();
            }
            catch (Exception ex)
            {
                Ui.Loi(ex);
            }
            finally
            {
                UseWaitCursor = false;
                khoa.Release();
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DangThietKe)
            {
                string? maSv = ConfigurationManager.AppSettings["MaSinhVien"];
                string? hoTen = ConfigurationManager.AppSettings["HoTenSinhVien"];
                string[] thongTin = new[] { maSv?.Trim(), hoTen?.Trim() }
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToArray()!;
                if (thongTin.Length > 0)
                    Text += " – " + string.Join(" – ", thongTin);

                // Gán CancelButton làm nút Thoát tự có DialogResult.Cancel, khiến hộp thoại đóng form hiện hai lần.
                if (CancelButton is Button btnThoat)
                    btnThoat.DialogResult = DialogResult.None;
            }
            base.OnLoad(e);
        }

        // Nút Thoát, phím Esc và nút X đều dẫn tới đây nên chỉ hỏi đúng một lần.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!DangThietKe && e.CloseReason == CloseReason.UserClosing)
            {
                if (khoa.CurrentCount == 0)
                {
                    Ui.ThongBao("Đang xử lý dữ liệu, vui lòng chờ xong rồi thoát.");
                    e.Cancel = true;
                }
                else
                {
                    e.Cancel = !Ui.XacNhan("Bạn có chắc muốn thoát?");
                }
            }
            base.OnFormClosing(e);
        }
    }
}
