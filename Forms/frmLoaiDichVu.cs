using QuanLyGiatLa.Business;
using QuanLyGiatLa.DataAccess.Entities;

namespace QuanLyGiatLa.View.Forms
{
    // Quản lý loại dịch vụ.
    // Luồng: sự kiện trên form -> ILoaiDichVuService (Business) -> ILoaiDichVuDAO (DataAccess) -> GiatLaDbContext -> SQL Server.
    public partial class frmLoaiDichVu : FormCoBan
    {
        private readonly ILoaiDichVuService loaiDichVuService;
        private bool dangNap;

        public frmLoaiDichVu(ILoaiDichVuService loaiDichVuService)
        {
            InitializeComponent();
            this.loaiDichVuService = loaiDichVuService;

            Ui.ThietLapLuoi(dgvLoaiDichVu);
            Ui.BieuTuong(btnMoi, BieuTuongNut.Moi);
            Ui.BieuTuong(btnThem, BieuTuongNut.Them);
            Ui.BieuTuong(btnSua, BieuTuongNut.Sua);
            Ui.BieuTuong(btnXoa, BieuTuongNut.Xoa);
            Ui.BieuTuong(btnThoat, BieuTuongNut.Thoat);
        }

        // ---------------- Sự kiện ----------------

        private async void frmLoaiDichVu_Load(object? sender, EventArgs e)
        {
            await ChayAsync(NapLuoiAsync);
        }

        private void dgvLoaiDichVu_SelectionChanged(object? sender, EventArgs e)
        {
            if (dangNap || Ui.DongChon<LoaiDichVu>(dgvLoaiDichVu) is not { } loai)
                return;

            txtMaLoai.Text = loai.MaLoai;
            txtTenLoai.Text = loai.TenLoai;
            DatCheDo(dangSua: true);
        }

        private void btnMoi_Click(object? sender, EventArgs e) => LamMoi();

        private async void btnThem_Click(object? sender, EventArgs e)
        {
            await ChayAsync(async () =>
            {
                LoaiDichVu loai = DocTuForm();
                await loaiDichVuService.ThemAsync(loai);
                await NapLuoiAsync();
                Ui.ThongBao($"Đã thêm loại dịch vụ {loai.MaLoai}.");
            });
        }

        private async void btnSua_Click(object? sender, EventArgs e)
        {
            await ChayAsync(async () =>
            {
                LoaiDichVu loai = DocTuForm();
                await loaiDichVuService.SuaAsync(loai);
                await NapLuoiAsync();
                Ui.ThongBao($"Đã cập nhật loại dịch vụ {loai.MaLoai}.");
            });
        }

        private async void btnXoa_Click(object? sender, EventArgs e)
        {
            string ma = txtMaLoai.Text;
            if (!Ui.XacNhan($"Xóa loại dịch vụ {ma}?"))
                return;

            await ChayAsync(async () =>
            {
                await loaiDichVuService.XoaAsync(ma);
                await NapLuoiAsync();
                Ui.ThongBao($"Đã xóa loại dịch vụ {ma}.");
            });
        }

        private void btnThoat_Click(object? sender, EventArgs e) => Close();

        private async void txtTimKiem_TextChanged(object? sender, EventArgs e) => await ChayAsync(NapLuoiAsync);

        // ---------------- Hàm phụ ----------------

        private async Task NapLuoiAsync()
        {
            List<LoaiDichVu> ds = await loaiDichVuService.SearchAsync(txtTimKiem.Text);
            dangNap = true;   // gán DataSource làm lưới tự chọn dòng đầu, không coi đó là người dùng chọn
            dgvLoaiDichVu.DataSource = ds;
            dangNap = false;
            lblTong.Text = $"Tổng: {ds.Count}";
            LamMoi(datConTro: !txtTimKiem.Focused);
        }

        private LoaiDichVu DocTuForm()
        {
            return new LoaiDichVu
            {
                MaLoai = txtMaLoai.Text,
                TenLoai = txtTenLoai.Text
            };
        }

        private void LamMoi(bool datConTro = true)
        {
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            Ui.BoChon(dgvLoaiDichVu);
            DatCheDo(dangSua: false);
            if (datConTro)
                txtMaLoai.Focus();
        }

        // Đang nhập mới: bật Thêm, tắt Sửa/Xóa. Đang sửa: ngược lại và khóa ô mã.
        private void DatCheDo(bool dangSua)
        {
            txtMaLoai.ReadOnly = dangSua;
            btnThem.Enabled = !dangSua;
            btnSua.Enabled = dangSua;
            btnXoa.Enabled = dangSua;
        }
    }
}
