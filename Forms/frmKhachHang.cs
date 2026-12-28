using QuanLyGiatLa.Business;
using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.View.Forms
{
    // Quản lý khách hàng.
    // Luồng: sự kiện trên form -> IKhachHangService (Business) -> IKhachHangDAO (DataAccess) -> GiatLaDbContext -> SQL Server.
    public partial class frmKhachHang : FormCoBan
    {
        private readonly IKhachHangService khachHangService;
        private bool dangNap;

        public frmKhachHang(IKhachHangService khachHangService)
        {
            InitializeComponent();
            this.khachHangService = khachHangService;

            Ui.ThietLapLuoi(dgvKhachHang);
            Ui.BieuTuong(btnMoi, BieuTuongNut.Moi);
            Ui.BieuTuong(btnThem, BieuTuongNut.Them);
            Ui.BieuTuong(btnSua, BieuTuongNut.Sua);
            Ui.BieuTuong(btnXoa, BieuTuongNut.Xoa);
            Ui.BieuTuong(btnThoat, BieuTuongNut.Thoat);
        }

        // ---------------- Sự kiện ----------------

        private async void frmKhachHang_Load(object? sender, EventArgs e)
        {
            await ChayAsync(NapLuoiAsync);
        }

        private void dgvKhachHang_SelectionChanged(object? sender, EventArgs e)
        {
            if (dangNap || Ui.DongChon<KhachHang>(dgvKhachHang) is not { } khach)
                return;

            txtMaKhach.Text = khach.MaKhach;
            txtHoTen.Text = khach.HoTen;
            txtSoDienThoai.Text = khach.SoDienThoai;
            txtDiaChi.Text = khach.DiaChi;
            txtDiem.Text = khach.DiemTichLuy.ToString();
            DatCheDo(dangSua: true);
        }

        private void btnMoi_Click(object? sender, EventArgs e) => LamMoi();

        private async void btnThem_Click(object? sender, EventArgs e)
        {
            await ChayAsync(async () =>
            {
                KhachHang khach = DocTuForm();
                await khachHangService.ThemAsync(khach);
                await NapLuoiAsync();
                Ui.ThongBao($"Đã thêm khách hàng {khach.MaKhach}.");
            });
        }

        private async void btnSua_Click(object? sender, EventArgs e)
        {
            await ChayAsync(async () =>
            {
                KhachHang khach = DocTuForm();
                await khachHangService.SuaAsync(khach);
                await NapLuoiAsync();
                Ui.ThongBao($"Đã cập nhật khách hàng {khach.MaKhach}.");
            });
        }

        private async void btnXoa_Click(object? sender, EventArgs e)
        {
            string ma = txtMaKhach.Text;
            if (!Ui.XacNhan($"Xóa khách hàng {ma}?"))
                return;

            await ChayAsync(async () =>
            {
                await khachHangService.XoaAsync(ma);
                await NapLuoiAsync();
                Ui.ThongBao($"Đã xóa khách hàng {ma}.");
            });
        }

        private void btnThoat_Click(object? sender, EventArgs e) => Close();

        private async void txtTimKiem_TextChanged(object? sender, EventArgs e) => await ChayAsync(NapLuoiAsync);

        // ---------------- Hàm phụ ----------------

        private async Task NapLuoiAsync()
        {
            List<KhachHang> ds = await khachHangService.SearchAsync(txtTimKiem.Text);
            dangNap = true;   // gán DataSource làm lưới tự chọn dòng đầu, không coi đó là người dùng chọn
            dgvKhachHang.DataSource = ds;
            dangNap = false;
            lblTong.Text = $"Tổng: {ds.Count}";
            LamMoi(datConTro: !txtTimKiem.Focused);
        }

        private KhachHang DocTuForm()
        {
            return new KhachHang
            {
                MaKhach = txtMaKhach.Text,
                HoTen = txtHoTen.Text,
                SoDienThoai = txtSoDienThoai.Text,
                DiaChi = txtDiaChi.Text
            };
        }

        private void LamMoi(bool datConTro = true)
        {
            txtMaKhach.Clear();
            txtHoTen.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
            txtDiem.Clear();
            Ui.BoChon(dgvKhachHang);
            DatCheDo(dangSua: false);
            if (datConTro)
                txtMaKhach.Focus();
        }

        // Đang nhập mới: bật Thêm, tắt Sửa/Xóa. Đang sửa: ngược lại và khóa ô mã.
        private void DatCheDo(bool dangSua)
        {
            txtMaKhach.ReadOnly = dangSua;
            btnThem.Enabled = !dangSua;
            btnSua.Enabled = dangSua;
            btnXoa.Enabled = dangSua;
        }
    }
}
