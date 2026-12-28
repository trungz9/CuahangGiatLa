using System.ComponentModel.DataAnnotations;
using QuanLyGiatLa.Business;
using QuanLyGiatLa.DataAccess.Entities;
using QuanLyGiatLa.DataAccess.Utilities;

namespace QuanLyGiatLa.View.Forms
{
    // Theo dõi đơn: bắt đầu giặt, đánh dấu từng món đã xong, hủy đơn.
    // Món cuối cùng xong thì Business tự chuyển đơn sang "Sẵn sàng trả".
    public partial class frmXuLyDon : FormCoBan
    {
        private readonly IDonGiatService donGiatService;
        private bool dangNap;

        public frmXuLyDon(IDonGiatService donGiatService)
        {
            InitializeComponent();
            this.donGiatService = donGiatService;

            Ui.ThietLapLuoi(dgvDonGiat);
            Ui.ThietLapLuoi(dgvChiTiet);
            Ui.ThietLapLuoi(dgvDoGiat);
            Ui.BieuTuong(btnBatDau, BieuTuongNut.BatDau);
            Ui.BieuTuong(btnXongMon, BieuTuongNut.Xong);
            Ui.BieuTuong(btnXongHet, BieuTuongNut.Xong);
            Ui.BieuTuong(btnHuyDon, BieuTuongNut.Xoa);
            Ui.BieuTuong(btnThoat, BieuTuongNut.Thoat);
        }

        // ---------------- Sự kiện ----------------

        private async void frmXuLyDon_Load(object? sender, EventArgs e)
        {
            dangNap = true;
            cboLocTrangThai.Items.Add("(Tất cả)");
            foreach (string ten in Enum.GetValues<TrangThaiDon>().Select(t => t.TenHienThi()))
                cboLocTrangThai.Items.Add(ten);
            cboLocTrangThai.SelectedIndex = 0;
            dangNap = false;
            await ChayAsync(NapLuoiAsync);
        }

        private async void txtTimKiem_TextChanged(object? sender, EventArgs e) => await ChayAsync(NapLuoiAsync);

        private async void cboLocTrangThai_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!dangNap)
                await ChayAsync(NapLuoiAsync);
        }

        private async void dgvDonGiat_SelectionChanged(object? sender, EventArgs e)
        {
            if (!dangNap)
                await ChayAsync(NapChiTietAsync);
        }

        private void dgvDonGiat_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDonGiat.Rows[e.RowIndex].DataBoundItem is not DonGiat don)
                return;
            bool chuaTra = don.TrangThai is TrangThaiDon.DaNhan or TrangThaiDon.DangGiat or TrangThaiDon.SanSang;
            if (chuaTra && don.NgayHenTra < DateTime.Now)
            {
                e.CellStyle!.ForeColor = Color.FromArgb(220, 38, 38);
                e.CellStyle.SelectionForeColor = Color.FromArgb(185, 28, 28);
            }
        }

        private async void btnBatDau_Click(object? sender, EventArgs e)
        {
            await ChayAsync(async () =>
            {
                string maDon = MaDonDangChon();
                await donGiatService.BatDauGiatAsync(maDon);
                await NapLuoiAsync();
            });
        }

        private async void btnXongMon_Click(object? sender, EventArgs e)
        {
            await ChayAsync(() => HoanThanhAsync(dgvDoGiat.SelectedRows.Cast<DataGridViewRow>()));
        }

        private async void btnXongHet_Click(object? sender, EventArgs e)
        {
            await ChayAsync(() => HoanThanhAsync(dgvDoGiat.Rows.Cast<DataGridViewRow>()));
        }

        private async void btnHuyDon_Click(object? sender, EventArgs e)
        {
            if (Ui.DongChon<DonGiat>(dgvDonGiat) is not { } don
                || !Ui.XacNhan($"Hủy đơn {don.MaDon}? Đơn đã hủy không khôi phục được."))
                return;

            await ChayAsync(async () =>
            {
                decimal phaiHoan = await donGiatService.HuyDonAsync(don.MaDon);
                await NapLuoiAsync();
                Ui.ThongBao($"Đã hủy đơn {don.MaDon}." +
                    (phaiHoan > 0 ? $"\nHoàn lại khách {Ui.Tien(phaiHoan)} tiền mặt." : string.Empty));
            });
        }

        private void btnThoat_Click(object? sender, EventArgs e) => Close();

        // ---------------- Hàm phụ ----------------

        private async Task NapLuoiAsync()
        {
            string? maDangChon = Ui.DongChon<DonGiat>(dgvDonGiat)?.MaDon;
            TrangThaiDon? trangThai = cboLocTrangThai.SelectedIndex > 0 ? (TrangThaiDon)(cboLocTrangThai.SelectedIndex - 1) : null;
            List<DonGiat> ds = await donGiatService.SearchAsync(txtTimKiem.Text, trangThai);

            dangNap = true;
            dgvDonGiat.DataSource = ds;
            Ui.ChonLai<DonGiat>(dgvDonGiat, d => d.MaDon == maDangChon);
            dangNap = false;
            lblTong.Text = $"Tổng: {ds.Count} đơn";
            await NapChiTietAsync();
        }

        private async Task NapChiTietAsync()
        {
            DonGiat? dong = Ui.DongChon<DonGiat>(dgvDonGiat);
            DonGiat? don = dong == null ? null : await donGiatService.GetChiTietAsync(dong.MaDon);

            dgvChiTiet.DataSource = don?.ChiTietDons.ToList();
            dgvDoGiat.DataSource = don?.DoGiats.OrderBy(d => d.MaDo).ToList();
            Ui.BoChon(dgvChiTiet);
            Ui.BoChon(dgvDoGiat);

            btnBatDau.Enabled = btnHuyDon.Enabled = don?.TrangThai == TrangThaiDon.DaNhan;
            btnXongMon.Enabled = btnXongHet.Enabled = don?.TrangThai == TrangThaiDon.DangGiat;
        }

        private async Task HoanThanhAsync(IEnumerable<DataGridViewRow> dongs)
        {
            string maDon = MaDonDangChon();
            List<string> dsMaDo = dongs.Select(d => ((DoGiat)d.DataBoundItem!).MaDo).ToList();
            bool xongHet = await donGiatService.HoanThanhDoAsync(maDon, dsMaDo);
            await NapLuoiAsync();
            if (xongHet)
                Ui.ThongBao($"Đơn {maDon} đã giặt xong, sẵn sàng trả khách.");
        }

        private string MaDonDangChon()
        {
            return Ui.DongChon<DonGiat>(dgvDonGiat)?.MaDon ?? throw new ValidationException("Vui lòng chọn đơn giặt.");
        }
    }
}
