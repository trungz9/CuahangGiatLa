using System.ComponentModel.DataAnnotations;
using QuanLyGiatLa.Business;
using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.View.Forms
{
    // Trả đồ: thu nốt tiền, chuyển đơn sang "Đã trả" và cộng điểm cho khách.
    // IDonGiatService.TraDoAsync ghi PhieuThu, DonGiat, KhachHang trong một transaction.
    public partial class frmTraDo : FormCoBan
    {
        private readonly IDonGiatService donGiatService;
        private bool dangNap;

        public frmTraDo(IDonGiatService donGiatService)
        {
            InitializeComponent();
            this.donGiatService = donGiatService;

            Ui.ThietLapLuoi(dgvDonGiat);
            Ui.ThietLapLuoi(dgvDoGiat);
            Ui.BieuTuong(btnTraDo, BieuTuongNut.Xong);
            Ui.BieuTuong(btnThoat, BieuTuongNut.Thoat);
        }

        // ---------------- Sự kiện ----------------

        private async void frmTraDo_Load(object? sender, EventArgs e)
        {
            Ui.NapComboEnum<HinhThucThanhToan>(cboHinhThuc);
            cboHinhThuc.SelectedIndex = 0;
            await ChayAsync(NapLuoiAsync);
        }

        private async void txtTimKiem_TextChanged(object? sender, EventArgs e) => await ChayAsync(NapLuoiAsync);

        private async void dgvDonGiat_SelectionChanged(object? sender, EventArgs e)
        {
            if (!dangNap)
                await ChayAsync(NapChiTietAsync);
        }

        private async void btnTraDo_Click(object? sender, EventArgs e)
        {
            if (Ui.DongChon<DonGiat>(dgvDonGiat) is not { } don
                || !Ui.XacNhan($"Thu {Ui.Tien(don.ConLai)} và trả đồ đơn {don.MaDon} cho {don.KhachHang?.HoTen}?"))
                return;

            await ChayAsync(async () =>
            {
                if (cboHinhThuc.SelectedValue is not HinhThucThanhToan hinhThuc)
                    throw new ValidationException("Vui lòng chọn hình thức thanh toán.");
                int diem = await donGiatService.TraDoAsync(don.MaDon, don.ConLai, hinhThuc);
                await NapLuoiAsync();
                Ui.ThongBao($"Đã trả đồ đơn {don.MaDon}. Khách được cộng {diem} điểm.");
            });
        }

        private void btnThoat_Click(object? sender, EventArgs e) => Close();

        // ---------------- Hàm phụ ----------------

        private async Task NapLuoiAsync()
        {
            List<DonGiat> ds = await donGiatService.SearchAsync(txtTimKiem.Text, TrangThaiDon.SanSang);
            dangNap = true;
            dgvDonGiat.DataSource = ds;
            Ui.BoChon(dgvDonGiat);
            dangNap = false;
            lblTong.Text = $"Tổng: {ds.Count} đơn";
            await NapChiTietAsync();
        }

        private async Task NapChiTietAsync()
        {
            DonGiat? don = Ui.DongChon<DonGiat>(dgvDonGiat);
            DonGiat? chiTiet = don == null ? null : await donGiatService.GetChiTietAsync(don.MaDon);

            dgvDoGiat.DataSource = chiTiet?.DoGiats.OrderBy(d => d.MaDo).ToList();
            Ui.BoChon(dgvDoGiat);
            lblDonGiaTri.Text = chiTiet == null ? "-" : $"{chiTiet.MaDon} ({chiTiet.KhachHang?.HoTen})";
            lblTongTienGiaTri.Text = chiTiet == null ? "-" : Ui.Tien(chiTiet.TongTien);
            lblDaThuGiaTri.Text = chiTiet == null ? "-" : Ui.Tien(chiTiet.DaThu);
            lblConLaiGiaTri.Text = chiTiet == null ? "-" : Ui.Tien(chiTiet.ConLai);
            btnTraDo.Enabled = chiTiet != null;
        }
    }
}
