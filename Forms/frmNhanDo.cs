using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using QuanLyGiatLa.Business;
using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.View.Forms
{
    // Nhận đồ và lập đơn. Dịch vụ và món đồ được gom tạm trên form; bấm "Lập đơn" mới gửi xuống
    // IDonGiatService.LapDonAsync để ghi DonGiat, ChiTietDon, DoGiat, PhieuThu trong một transaction.
    public partial class frmNhanDo : FormCoBan
    {
        private readonly IDonGiatService donGiatService;
        private readonly IDichVuService dichVuService;
        private readonly IKhachHangService khachHangService;
        private readonly INhanVienService nhanVienService;

        private readonly BindingList<DongDichVu> dsDichVu = new();
        private readonly BindingList<MonDo> dsMonDo = new();

        public frmNhanDo(IDonGiatService donGiatService, IDichVuService dichVuService,
            IKhachHangService khachHangService, INhanVienService nhanVienService)
        {
            InitializeComponent();
            this.donGiatService = donGiatService;
            this.dichVuService = dichVuService;
            this.khachHangService = khachHangService;
            this.nhanVienService = nhanVienService;

            Ui.ThietLapLuoi(dgvDichVu);
            Ui.ThietLapLuoi(dgvDoGiat);
            dgvDichVu.DataSource = dsDichVu;
            dgvDoGiat.DataSource = dsMonDo;
            Ui.BieuTuong(btnThemDichVu, BieuTuongNut.Them);
            Ui.BieuTuong(btnThemDo, BieuTuongNut.Them);
            Ui.BieuTuong(btnMoi, BieuTuongNut.Moi);
            Ui.BieuTuong(btnLapDon, BieuTuongNut.Xong);
            Ui.BieuTuong(btnThoat, BieuTuongNut.Thoat);

            // Enter thực hiện nút Thêm của khung đang nhập.
            grpDichVu.Enter += (_, _) => AcceptButton = btnThemDichVu;
            grpDoGiat.Enter += (_, _) => AcceptButton = btnThemDo;
            grpDichVu.Leave += (_, _) => AcceptButton = null;
            grpDoGiat.Leave += (_, _) => AcceptButton = null;

            // Dấu thập phân kiểu Việt Nam là dấu phẩy; gõ dấu chấm cũng hiểu là dấu phẩy.
            nudSoLuong.KeyPress += (_, e) => e.KeyChar = e.KeyChar == '.' ? ',' : e.KeyChar;
        }

        // ---------------- Sự kiện ----------------

        private async void frmNhanDo_Load(object? sender, EventArgs e)
        {
            await ChayAsync(async () =>
            {
                Ui.NapComboEnum<HinhThucThanhToan>(cboHinhThuc);
                await NapDanhMucAsync();
                LamMoi();
            });
        }

        private void cboKhach_SelectedIndexChanged(object? sender, EventArgs e) => TinhTien();

        private void btnThemDichVu_Click(object? sender, EventArgs e)
        {
            if (cboDichVu.SelectedItem is not DichVu dichVu)
            {
                Ui.ThongBao("Vui lòng chọn dịch vụ.");
                return;
            }
            if (nudSoLuong.Value <= 0)
            {
                Ui.ThongBao("Số lượng phải lớn hơn 0.");
                return;
            }

            // Chọn lại dịch vụ đã có thì cộng dồn số lượng.
            DongDichVu? dongCu = dsDichVu.FirstOrDefault(d => d.DichVu.MaDichVu == dichVu.MaDichVu);
            if (dongCu != null)
                dsDichVu[dsDichVu.IndexOf(dongCu)] = new DongDichVu(dichVu, dongCu.SoLuong + nudSoLuong.Value);
            else
                dsDichVu.Add(new DongDichVu(dichVu, nudSoLuong.Value));

            DeXuatNgayHen();
            TinhTien();
            nudSoLuong.Value = 1;
            cboDichVu.SelectedIndex = -1;
            cboDichVu.Focus();
        }

        private void btnBoDichVu_Click(object? sender, EventArgs e)
        {
            if (Ui.DongChon<DongDichVu>(dgvDichVu) is not { } dong)
                return;
            dsDichVu.Remove(dong);
            DeXuatNgayHen();
            TinhTien();
        }

        private void btnThemDo_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMoTa.Text))
            {
                Ui.ThongBao("Vui lòng nhập mô tả món đồ, ví dụ \"Áo sơ mi trắng\".");
                txtMoTa.Focus();
                return;
            }
            dsMonDo.Add(new MonDo(txtMoTa.Text.Trim(), txtTinhTrang.Text.Trim()));
            txtMoTa.Clear();
            txtTinhTrang.Clear();
            txtMoTa.Focus();
        }

        private void btnBoDo_Click(object? sender, EventArgs e)
        {
            // Xóa theo vị trí dòng vì hai món có thể mô tả giống hệt nhau.
            if (dgvDoGiat.SelectedRows.Count > 0)
                dsMonDo.RemoveAt(dgvDoGiat.SelectedRows[0].Index);
        }

        private void btnMoi_Click(object? sender, EventArgs e)
        {
            if (dsDichVu.Count + dsMonDo.Count == 0 || Ui.XacNhan("Bỏ thông tin đơn đang nhập?"))
                LamMoi();
        }

        private async void btnLapDon_Click(object? sender, EventArgs e)
        {
            await ChayAsync(async () =>
            {
                if (cboHinhThuc.SelectedValue is not HinhThucThanhToan hinhThuc)
                    throw new ValidationException("Vui lòng chọn hình thức thanh toán.");

                DonGiat don = await donGiatService.LapDonAsync(new YeuCauLapDon
                {
                    MaKhach = cboKhach.SelectedValue as string ?? string.Empty,
                    MaNhanVien = cboNhanVien.SelectedValue as string ?? string.Empty,
                    NgayHenTra = dtpNgayHenTra.Value,
                    GhiChu = txtGhiChu.Text,
                    TraTruoc = Ui.DocTien(txtTraTruoc.Text, "Tiền trả trước"),
                    HinhThuc = hinhThuc,
                    DichVus = dsDichVu.Select(d => new DichVuChon(d.DichVu.MaDichVu, d.SoLuong)).ToList(),
                    MonDos = dsMonDo.ToList()
                });

                Ui.ThongBao($"Đã lập đơn {don.MaDon}.\nTổng tiền: {Ui.Tien(don.TongTien)}" +
                    $"\nMã thẻ gắn đồ: {don.DoGiats.First().MaDo} đến {don.DoGiats.Last().MaDo}");
                await NapDanhMucAsync();   // lấy lại giá và điểm mới nhất cho đơn tiếp theo
                LamMoi();
            });
        }

        private void btnThoat_Click(object? sender, EventArgs e) => Close();

        // ---------------- Hàm phụ ----------------

        private async Task NapDanhMucAsync()
        {
            List<KhachHang> dsKhach = await khachHangService.SearchAsync();
            cboKhach.FormattingEnabled = true;
            cboKhach.Format -= DinhDangKhach;
            cboKhach.Format += DinhDangKhach;
            Ui.NapCombo(cboKhach, dsKhach, nameof(KhachHang.HoTen), nameof(KhachHang.MaKhach));
            Ui.NapCombo(cboNhanVien, await nhanVienService.SearchAsync(chiDangLam: true),
                nameof(NhanVien.HoTen), nameof(NhanVien.MaNhanVien));
            Ui.NapCombo(cboDichVu, await dichVuService.SearchAsync(), nameof(DichVu.TenDichVu), nameof(DichVu.MaDichVu));
        }

        private static void DinhDangKhach(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is KhachHang khach)
                e.Value = $"{khach.SoDienThoai} - {khach.HoTen}";
        }

        // Đề xuất ngày hẹn theo dịch vụ lâu nhất, cộng 1 giờ dự phòng và làm tròn lên giờ chẵn.
        private void DeXuatNgayHen()
        {
            int soGio = dsDichVu.Count == 0 ? 24 : dsDichVu.Max(d => d.DichVu.SoGioXuLy);
            DateTime hen = DateTime.Now.AddHours(soGio + 2);
            dtpNgayHenTra.Value = new DateTime(hen.Year, hen.Month, hen.Day, hen.Hour, 0, 0);
        }

        // Chỉ để xem trước, dùng chung công thức với Business; số tiền lưu do Business tính lại.
        private void TinhTien()
        {
            var khach = cboKhach.SelectedItem as KhachHang;
            int diem = khach?.DiemTichLuy ?? 0;
            lblHang.Text = khach == null
                ? "Chưa chọn khách"
                : $"{diem} điểm, giảm {ChinhSachKhachHang.TyLeGiam(diem):P0}";

            TienDon tien = ChinhSachKhachHang.TinhTien(dsDichVu.Select(d => d.ThanhTien), diem);
            lblTienDichVuGiaTri.Text = Ui.Tien(tien.TienDichVu);
            lblGiamGiaGiaTri.Text = Ui.Tien(tien.GiamGia);
            lblTongTienGiaTri.Text = Ui.Tien(tien.TongTien);
        }

        private void LamMoi()
        {
            dsDichVu.Clear();
            dsMonDo.Clear();
            cboKhach.SelectedIndex = -1;
            cboKhach.Text = string.Empty;
            cboDichVu.SelectedIndex = -1;
            cboNhanVien.SelectedIndex = -1;
            cboHinhThuc.SelectedIndex = 0;
            nudSoLuong.Value = 1;
            txtGhiChu.Clear();
            txtMoTa.Clear();
            txtTinhTrang.Clear();
            txtTraTruoc.Text = "0";
            DeXuatNgayHen();
            TinhTien();
            cboKhach.Focus();
        }

        // Một dòng dịch vụ trên lưới.
        private sealed record DongDichVu(DichVu DichVu, decimal SoLuong)
        {
            public string TenDichVu => DichVu.TenDichVu;
            public DonViTinh DonViTinh => DichVu.DonViTinh;
            public decimal DonGia => DichVu.DonGia;
            public decimal ThanhTien => ChinhSachKhachHang.LamTron(SoLuong * DonGia);
        }
    }
}
