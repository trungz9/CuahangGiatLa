using Microsoft.Extensions.DependencyInjection;
using QuanLyGiatLa.Business;
using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.View.Forms
{
    // Form chính: tạo/cập nhật CSDL khi khởi động, mở các form chức năng, hiện tình hình đơn.
    public partial class frmChinh : FormCoBan
    {
        private readonly IServiceScopeFactory scopeFactory;
        private readonly IKhoiTaoService khoiTaoService;
        private readonly IDonGiatService donGiatService;

        public frmChinh(IServiceScopeFactory scopeFactory, IKhoiTaoService khoiTaoService, IDonGiatService donGiatService)
        {
            InitializeComponent();
            this.scopeFactory = scopeFactory;
            this.khoiTaoService = khoiTaoService;
            this.donGiatService = donGiatService;
            Ui.BieuTuong(btnThoat, BieuTuongNut.Thoat);
        }

        private async void frmChinh_Load(object? sender, EventArgs e)
        {
            // Chưa có CSDL thì các chức năng chưa dùng được.
            grpNghiepVu.Enabled = grpDanhMuc.Enabled = false;
            await ChayAsync(async () =>
            {
                try
                {
                    await khoiTaoService.KhoiTaoAsync();
                    await NapThongKeAsync();
                    grpNghiepVu.Enabled = grpDanhMuc.Enabled = true;
                }
                catch
                {
                    lblThongKe.Text = "Không kết nối được cơ sở dữ liệu.\nKiểm tra chuỗi kết nối trong App.config rồi mở lại.";
                    throw;
                }
            });
        }

        // Mỗi form chạy trong một scope riêng nên có DbContext riêng; đóng form là giải phóng.
        private async Task MoFormAsync<TForm>() where TForm : Form
        {
            using (IServiceScope scope = scopeFactory.CreateScope())
            using (TForm form = scope.ServiceProvider.GetRequiredService<TForm>())
            {
                form.ShowDialog(this);
            }
            await ChayAsync(NapThongKeAsync);
        }

        private async Task NapThongKeAsync()
        {
            Dictionary<TrangThaiDon, int> dem = await donGiatService.DemTheoTrangThaiAsync();
            int So(TrangThaiDon t) => dem.GetValueOrDefault(t);
            lblThongKe.Text = $"Đã nhận, chờ giặt: {So(TrangThaiDon.DaNhan)}        Đang giặt: {So(TrangThaiDon.DangGiat)}\n\n" +
                $"Sẵn sàng trả: {So(TrangThaiDon.SanSang)}        Đã trả: {So(TrangThaiDon.DaTra)}        Đã hủy: {So(TrangThaiDon.DaHuy)}";
        }

        private async void btnNhanDo_Click(object? sender, EventArgs e) => await MoFormAsync<frmNhanDo>();
        private async void btnXuLyDon_Click(object? sender, EventArgs e) => await MoFormAsync<frmXuLyDon>();
        private async void btnTraDo_Click(object? sender, EventArgs e) => await MoFormAsync<frmTraDo>();
        private async void btnThongKe_Click(object? sender, EventArgs e) => await MoFormAsync<frmThongKe>();
        private async void btnLoaiDichVu_Click(object? sender, EventArgs e) => await MoFormAsync<frmLoaiDichVu>();
        private async void btnDichVu_Click(object? sender, EventArgs e) => await MoFormAsync<frmDichVu>();
        private async void btnKhachHang_Click(object? sender, EventArgs e) => await MoFormAsync<frmKhachHang>();
        private async void btnNhanVien_Click(object? sender, EventArgs e) => await MoFormAsync<frmNhanVien>();

        private void btnThoat_Click(object? sender, EventArgs e) => Close();
    }
}
