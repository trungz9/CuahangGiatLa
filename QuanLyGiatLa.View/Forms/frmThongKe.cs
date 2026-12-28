using QuanLyGiatLa.Business;
using QuanLyGiatLa.DataAccess;

namespace QuanLyGiatLa.View.Forms
{
    // Thống kê tiền thu theo ngày và giá trị theo dịch vụ (truy vấn nối nhiều bảng).
    public partial class frmThongKe : FormCoBan
    {
        private readonly IThongKeService thongKeService;

        public frmThongKe(IThongKeService thongKeService)
        {
            InitializeComponent();
            this.thongKeService = thongKeService;
            Ui.ThietLapLuoi(dgvTheoNgay);
            Ui.ThietLapLuoi(dgvTheoDichVu);
            Ui.BieuTuong(btnThoat, BieuTuongNut.Thoat);
        }

        private async void frmThongKe_Load(object? sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            await ChayAsync(NapAsync);
        }

        private async void btnXem_Click(object? sender, EventArgs e) => await ChayAsync(NapAsync);

        private void btnThoat_Click(object? sender, EventArgs e) => Close();

        private async Task NapAsync()
        {
            List<DoanhThuNgay> theoNgay = await thongKeService.DoanhThuTheoNgayAsync(dtpTuNgay.Value, dtpDenNgay.Value);
            dgvTheoNgay.DataSource = theoNgay;
            dgvTheoDichVu.DataSource = await thongKeService.DoanhThuTheoDichVuAsync(dtpTuNgay.Value, dtpDenNgay.Value);
            lblTong.Text = $"Tổng thực thu: {Ui.Tien(theoNgay.Sum(d => d.ThucThu))}";
        }
    }
}
