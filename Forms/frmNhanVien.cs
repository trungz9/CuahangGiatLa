using QuanLyGiatLa.Business;
using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.View.Forms
{
    // Quản lý nhân viên.
    // Luồng: sự kiện trên form -> INhanVienService (Business) -> INhanVienDAO (DataAccess) -> GiatLaDbContext -> SQL Server.
    public partial class frmNhanVien : FormCoBan
    {
        private readonly INhanVienService nhanVienService;
        private bool dangNap;

        public frmNhanVien(INhanVienService nhanVienService)
        {
            InitializeComponent();
            this.nhanVienService = nhanVienService;

            Ui.ThietLapLuoi(dgvNhanVien);
            Ui.BieuTuong(btnMoi, BieuTuongNut.Moi);
            Ui.BieuTuong(btnThem, BieuTuongNut.Them);
            Ui.BieuTuong(btnSua, BieuTuongNut.Sua);
            Ui.BieuTuong(btnXoa, BieuTuongNut.Xoa);
            Ui.BieuTuong(btnThoat, BieuTuongNut.Thoat);
        }

        // ---------------- Sự kiện ----------------

        private async void frmNhanVien_Load(object? sender, EventArgs e)
        {
            await ChayAsync(NapLuoiAsync);
        }

        private void dgvNhanVien_SelectionChanged(object? sender, EventArgs e)
        {
            if (dangNap || Ui.DongChon<NhanVien>(dgvNhanVien) is not { } nhanVien)
                return;

            txtMaNhanVien.Text = nhanVien.MaNhanVien;
            txtHoTen.Text = nhanVien.HoTen;
            txtSoDienThoai.Text = nhanVien.SoDienThoai;
            dtpNgayVaoLam.Value = nhanVien.NgayVaoLam;
            chkDangLam.Checked = nhanVien.DangLam;
            DatCheDo(dangSua: true);
        }

        private void btnMoi_Click(object? sender, EventArgs e) => LamMoi();

        private async void btnThem_Click(object? sender, EventArgs e)
        {
            await ChayAsync(async () =>
            {
                NhanVien nhanVien = DocTuForm();
                await nhanVienService.ThemAsync(nhanVien);
                await NapLuoiAsync();
                Ui.ThongBao($"Đã thêm nhân viên {nhanVien.MaNhanVien}.");
            });
        }

        private async void btnSua_Click(object? sender, EventArgs e)
        {
            await ChayAsync(async () =>
            {
                NhanVien nhanVien = DocTuForm();
                await nhanVienService.SuaAsync(nhanVien);
                await NapLuoiAsync();
                Ui.ThongBao($"Đã cập nhật nhân viên {nhanVien.MaNhanVien}.");
            });
        }

        private async void btnXoa_Click(object? sender, EventArgs e)
        {
            string ma = txtMaNhanVien.Text;
            if (!Ui.XacNhan($"Xóa nhân viên {ma}?"))
                return;

            await ChayAsync(async () =>
            {
                await nhanVienService.XoaAsync(ma);
                await NapLuoiAsync();
                Ui.ThongBao($"Đã xóa nhân viên {ma}.");
            });
        }

        private void btnThoat_Click(object? sender, EventArgs e) => Close();

        private async void txtTimKiem_TextChanged(object? sender, EventArgs e) => await ChayAsync(NapLuoiAsync);

        // ---------------- Hàm phụ ----------------

        private async Task NapLuoiAsync()
        {
            List<NhanVien> ds = await nhanVienService.SearchAsync(txtTimKiem.Text);
            dangNap = true;   // gán DataSource làm lưới tự chọn dòng đầu, không coi đó là người dùng chọn
            dgvNhanVien.DataSource = ds;
            dangNap = false;
            lblTong.Text = $"Tổng: {ds.Count}";
            LamMoi(datConTro: !txtTimKiem.Focused);
        }

        private NhanVien DocTuForm()
        {
            return new NhanVien
            {
                MaNhanVien = txtMaNhanVien.Text,
                HoTen = txtHoTen.Text,
                SoDienThoai = txtSoDienThoai.Text,
                NgayVaoLam = dtpNgayVaoLam.Value,
                DangLam = chkDangLam.Checked
            };
        }

        private void LamMoi(bool datConTro = true)
        {
            txtMaNhanVien.Clear();
            txtHoTen.Clear();
            txtSoDienThoai.Clear();
            dtpNgayVaoLam.Value = DateTime.Today;
            chkDangLam.Checked = true;
            Ui.BoChon(dgvNhanVien);
            DatCheDo(dangSua: false);
            if (datConTro)
                txtMaNhanVien.Focus();
        }

        // Đang nhập mới: bật Thêm, tắt Sửa/Xóa. Đang sửa: ngược lại và khóa ô mã.
        private void DatCheDo(bool dangSua)
        {
            txtMaNhanVien.ReadOnly = dangSua;
            btnThem.Enabled = !dangSua;
            btnSua.Enabled = dangSua;
            btnXoa.Enabled = dangSua;
        }
    }
}
