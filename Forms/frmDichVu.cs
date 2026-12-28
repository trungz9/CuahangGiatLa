using System.ComponentModel.DataAnnotations;
using QuanLyGiatLa.Business;
using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.View.Forms
{
    // Quản lý dịch vụ, kèm nhập/xuất Excel.
    // Luồng: sự kiện trên form -> IDichVuService (Business) -> IDichVuDAO (DataAccess) -> GiatLaDbContext -> SQL Server.
    public partial class frmDichVu : FormCoBan
    {
        private const string LocFileExcel = "Excel (*.xlsx)|*.xlsx";

        private readonly IDichVuService dichVuService;
        private readonly ILoaiDichVuService loaiDichVuService;
        private readonly IDichVuExcelService excelService;
        private bool dangNap;

        public frmDichVu(IDichVuService dichVuService, ILoaiDichVuService loaiDichVuService, IDichVuExcelService excelService)
        {
            InitializeComponent();
            this.dichVuService = dichVuService;
            this.loaiDichVuService = loaiDichVuService;
            this.excelService = excelService;

            Ui.ThietLapLuoi(dgvDichVu);
            Ui.BieuTuong(btnMoi, BieuTuongNut.Moi);
            Ui.BieuTuong(btnThem, BieuTuongNut.Them);
            Ui.BieuTuong(btnSua, BieuTuongNut.Sua);
            Ui.BieuTuong(btnXoa, BieuTuongNut.Xoa);
            Ui.BieuTuong(btnNhapExcel, BieuTuongNut.Nhap);
            Ui.BieuTuong(btnXuatExcel, BieuTuongNut.Xuat);
            Ui.BieuTuong(btnThoat, BieuTuongNut.Thoat);
        }

        // ---------------- Sự kiện ----------------

        private async void frmDichVu_Load(object? sender, EventArgs e)
        {
            await ChayAsync(async () =>
            {
                List<LoaiDichVu> dsLoai = await loaiDichVuService.SearchAsync();
                var dsLoc = new List<LoaiDichVu> { new() { MaLoai = "", TenLoai = "(Tất cả)" } };
                dsLoc.AddRange(dsLoai);

                dangNap = true;
                Ui.NapComboEnum<DonViTinh>(cboDonViTinh);
                Ui.NapCombo(cboLoai, dsLoai, nameof(LoaiDichVu.TenLoai), nameof(LoaiDichVu.MaLoai));
                Ui.NapCombo(cboLocLoai, dsLoc, nameof(LoaiDichVu.TenLoai), nameof(LoaiDichVu.MaLoai));
                cboLocLoai.SelectedIndex = 0;
                dangNap = false;

                await NapLuoiAsync();
            });
        }

        private void dgvDichVu_SelectionChanged(object? sender, EventArgs e)
        {
            if (dangNap || Ui.DongChon<DichVu>(dgvDichVu) is not { } dichVu)
                return;

            cboLoai.SelectedValue = dichVu.MaLoai;   // chọn theo khóa ngoại
            txtMaDichVu.Text = dichVu.MaDichVu;
            txtTenDichVu.Text = dichVu.TenDichVu;
            cboDonViTinh.SelectedValue = dichVu.DonViTinh;
            txtDonGia.Text = dichVu.DonGia.ToString("0");
            txtSoGio.Text = dichVu.SoGioXuLy.ToString();
            DatCheDo(dangSua: true);
        }

        private void btnMoi_Click(object? sender, EventArgs e) => LamMoi();

        private async void btnThem_Click(object? sender, EventArgs e)
        {
            await ChayAsync(async () =>
            {
                DichVu dichVu = DocTuForm();
                await dichVuService.ThemAsync(dichVu);
                await NapLuoiAsync();
                Ui.ThongBao($"Đã thêm dịch vụ {dichVu.MaDichVu}.");
            });
        }

        private async void btnSua_Click(object? sender, EventArgs e)
        {
            await ChayAsync(async () =>
            {
                DichVu dichVu = DocTuForm();
                await dichVuService.SuaAsync(dichVu);
                await NapLuoiAsync();
                Ui.ThongBao($"Đã cập nhật dịch vụ {dichVu.MaDichVu}.");
            });
        }

        private async void btnXoa_Click(object? sender, EventArgs e)
        {
            string ma = txtMaDichVu.Text;
            if (!Ui.XacNhan($"Xóa dịch vụ {ma}?"))
                return;

            await ChayAsync(async () =>
            {
                await dichVuService.XoaAsync(ma);
                await NapLuoiAsync();
                Ui.ThongBao($"Đã xóa dịch vụ {ma}.");
            });
        }

        private async void btnNhapExcel_Click(object? sender, EventArgs e)
        {
            using var hopThoai = new OpenFileDialog { Filter = LocFileExcel, Title = "Chọn file dịch vụ" };
            if (hopThoai.ShowDialog(this) != DialogResult.OK
                || !Ui.XacNhan("Dịch vụ có mã đã tồn tại sẽ được cập nhật theo file. Tiếp tục nhập?"))
                return;

            await ChayAsync(async () =>
            {
                KetQuaNhapExcel ketQua = await excelService.NhapAsync(hopThoai.FileName);
                await NapLuoiAsync();
                Ui.ThongBao($"Đã thêm {ketQua.SoThem} và cập nhật {ketQua.SoCapNhat} dịch vụ.");
            });
        }

        private async void btnXuatExcel_Click(object? sender, EventArgs e)
        {
            using var hopThoai = new SaveFileDialog { Filter = LocFileExcel, FileName = $"DichVu_{DateTime.Today:yyyyMMdd}.xlsx" };
            if (hopThoai.ShowDialog(this) != DialogResult.OK)
                return;

            await ChayAsync(async () =>
            {
                int soDong = await excelService.XuatAsync(hopThoai.FileName);
                Ui.ThongBao($"Đã xuất {soDong} dịch vụ ra file:\n{hopThoai.FileName}");
            });
        }

        private void btnThoat_Click(object? sender, EventArgs e) => Close();

        private async void txtTimKiem_TextChanged(object? sender, EventArgs e) => await ChayAsync(NapLuoiAsync);

        private async void cboLocLoai_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!dangNap)
                await ChayAsync(NapLuoiAsync);
        }

        // ---------------- Hàm phụ ----------------

        private async Task NapLuoiAsync()
        {
            List<DichVu> ds = await dichVuService.SearchAsync(txtTimKiem.Text, cboLocLoai.SelectedValue as string);
            dangNap = true;   // gán DataSource làm lưới tự chọn dòng đầu, không coi đó là người dùng chọn
            dgvDichVu.DataSource = ds;
            dangNap = false;
            lblTong.Text = $"Tổng: {ds.Count}";
            LamMoi(datConTro: !txtTimKiem.Focused);
        }

        private DichVu DocTuForm()
        {
            if (cboDonViTinh.SelectedValue is not DonViTinh donViTinh)
                throw new ValidationException("Vui lòng chọn đơn vị tính.");

            return new DichVu
            {
                MaDichVu = txtMaDichVu.Text,
                TenDichVu = txtTenDichVu.Text,
                MaLoai = cboLoai.SelectedValue as string ?? string.Empty,
                DonViTinh = donViTinh,
                DonGia = Ui.DocTien(txtDonGia.Text, "Đơn giá"),
                SoGioXuLy = Ui.DocSoNguyen(txtSoGio.Text, "Số giờ xử lý")
            };
        }

        private void LamMoi(bool datConTro = true)
        {
            cboLoai.SelectedIndex = -1;
            txtMaDichVu.Clear();
            txtTenDichVu.Clear();
            cboDonViTinh.SelectedIndex = -1;
            txtDonGia.Clear();
            txtSoGio.Clear();
            Ui.BoChon(dgvDichVu);
            DatCheDo(dangSua: false);
            if (datConTro)
                txtMaDichVu.Focus();
        }

        // Đang nhập mới: bật Thêm, tắt Sửa/Xóa. Đang sửa: ngược lại và khóa ô mã.
        private void DatCheDo(bool dangSua)
        {
            txtMaDichVu.ReadOnly = dangSua;
            btnThem.Enabled = !dangSua;
            btnSua.Enabled = dangSua;
            btnXoa.Enabled = dangSua;
        }
    }
}
