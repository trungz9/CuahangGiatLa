namespace QuanLyGiatLa.View.Forms
{
    partial class frmXuLyDon
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            grpDanhSach = new GroupBox();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblLocTrangThai = new Label();
            cboLocTrangThai = new ComboBox();
            lblTong = new Label();
            dgvDonGiat = new DataGridView();
            colMaDon = new DataGridViewTextBoxColumn();
            colKhach = new DataGridViewTextBoxColumn();
            colNhanVien = new DataGridViewTextBoxColumn();
            colNgayNhan = new DataGridViewTextBoxColumn();
            colNgayHenTra = new DataGridViewTextBoxColumn();
            colTongTien = new DataGridViewTextBoxColumn();
            colConLai = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            grpDichVu = new GroupBox();
            dgvChiTiet = new DataGridView();
            colTenDichVu = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            grpDoGiat = new GroupBox();
            dgvDoGiat = new DataGridView();
            colMaDo = new DataGridViewTextBoxColumn();
            colMoTa = new DataGridViewTextBoxColumn();
            colTinhTrang = new DataGridViewTextBoxColumn();
            colTrangThaiDo = new DataGridViewTextBoxColumn();
            btnBatDau = new Button();
            btnXongMon = new Button();
            btnXongHet = new Button();
            btnHuyDon = new Button();
            btnThoat = new Button();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonGiat).BeginInit();
            grpDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            grpDoGiat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoGiat).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTieuDe.BackColor = Color.FromArgb(29, 78, 216);
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(1200, 48);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "THEO DÕI VÀ XỬ LÝ ĐƠN GIẶT";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpDanhSach.BackColor = Color.White;
            grpDanhSach.Controls.Add(lblTimKiem);
            grpDanhSach.Controls.Add(txtTimKiem);
            grpDanhSach.Controls.Add(lblLocTrangThai);
            grpDanhSach.Controls.Add(cboLocTrangThai);
            grpDanhSach.Controls.Add(lblTong);
            grpDanhSach.Controls.Add(dgvDonGiat);
            grpDanhSach.ForeColor = Color.FromArgb(30, 41, 59);
            grpDanhSach.Location = new Point(14, 60);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(1172, 304);
            grpDanhSach.TabIndex = 1;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách đơn (đơn quá hẹn hiện chữ đỏ)";
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(14, 32);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(70, 19);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(92, 29);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Mã đơn, tên hoặc SĐT khách";
            txtTimKiem.Size = new Size(290, 25);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // lblLocTrangThai
            // 
            lblLocTrangThai.AutoSize = true;
            lblLocTrangThai.Location = new Point(404, 32);
            lblLocTrangThai.Name = "lblLocTrangThai";
            lblLocTrangThai.Size = new Size(74, 19);
            lblLocTrangThai.TabIndex = 2;
            lblLocTrangThai.Text = "Trạng thái:";
            // 
            // cboLocTrangThai
            // 
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.FormattingEnabled = true;
            cboLocTrangThai.Location = new Point(484, 29);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(190, 25);
            cboLocTrangThai.TabIndex = 3;
            cboLocTrangThai.SelectedIndexChanged += cboLocTrangThai_SelectedIndexChanged;
            // 
            // lblTong
            // 
            lblTong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTong.ForeColor = Color.FromArgb(30, 64, 175);
            lblTong.Location = new Point(998, 30);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(160, 24);
            lblTong.TabIndex = 4;
            lblTong.Text = "Tổng: 0";
            lblTong.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvDonGiat
            // 
            dgvDonGiat.AllowUserToAddRows = false;
            dgvDonGiat.AllowUserToDeleteRows = false;
            dgvDonGiat.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvDonGiat.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvDonGiat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDonGiat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDonGiat.BackgroundColor = Color.White;
            dgvDonGiat.BorderStyle = BorderStyle.FixedSingle;
            dgvDonGiat.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvDonGiat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvDonGiat.ColumnHeadersHeight = 34;
            dgvDonGiat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDonGiat.Columns.AddRange(new DataGridViewColumn[] { colMaDon, colKhach, colNhanVien, colNgayNhan, colNgayHenTra, colTongTien, colConLai, colTrangThai });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvDonGiat.DefaultCellStyle = dataGridViewCellStyle3;
            dgvDonGiat.EnableHeadersVisualStyles = false;
            dgvDonGiat.GridColor = Color.FromArgb(226, 232, 240);
            dgvDonGiat.Location = new Point(14, 64);
            dgvDonGiat.MultiSelect = false;
            dgvDonGiat.Name = "dgvDonGiat";
            dgvDonGiat.ReadOnly = true;
            dgvDonGiat.RowHeadersVisible = false;
            dgvDonGiat.RowTemplate.Height = 30;
            dgvDonGiat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonGiat.Size = new Size(1144, 226);
            dgvDonGiat.TabIndex = 5;
            dgvDonGiat.CellFormatting += dgvDonGiat_CellFormatting;
            dgvDonGiat.SelectionChanged += dgvDonGiat_SelectionChanged;
            // 
            // colMaDon
            // 
            colMaDon.DataPropertyName = "MaDon";
            colMaDon.FillWeight = 80F;
            colMaDon.HeaderText = "Mã đơn";
            colMaDon.MinimumWidth = 118;
            colMaDon.Name = "colMaDon";
            colMaDon.ReadOnly = true;
            // 
            // colKhach
            // 
            colKhach.DataPropertyName = "KhachHang";
            colKhach.FillWeight = 105F;
            colKhach.HeaderText = "Khách hàng";
            colKhach.MinimumWidth = 135;
            colKhach.Name = "colKhach";
            colKhach.ReadOnly = true;
            // 
            // colNhanVien
            // 
            colNhanVien.DataPropertyName = "NhanVien";
            colNhanVien.FillWeight = 88F;
            colNhanVien.HeaderText = "Nhân viên";
            colNhanVien.MinimumWidth = 115;
            colNhanVien.Name = "colNhanVien";
            colNhanVien.ReadOnly = true;
            // 
            // colNgayNhan
            // 
            colNgayNhan.DataPropertyName = "NgayNhan";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "dd/MM/yyyy HH:mm";
            colNgayNhan.DefaultCellStyle = dataGridViewCellStyle4;
            colNgayNhan.FillWeight = 92F;
            colNgayNhan.HeaderText = "Ngày nhận";
            colNgayNhan.MinimumWidth = 126;
            colNgayNhan.Name = "colNgayNhan";
            colNgayNhan.ReadOnly = true;
            // 
            // colNgayHenTra
            // 
            colNgayHenTra.DataPropertyName = "NgayHenTra";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Format = "dd/MM/yyyy HH:mm";
            colNgayHenTra.DefaultCellStyle = dataGridViewCellStyle5;
            colNgayHenTra.FillWeight = 92F;
            colNgayHenTra.HeaderText = "Hẹn trả";
            colNgayHenTra.MinimumWidth = 126;
            colNgayHenTra.Name = "colNgayHenTra";
            colNgayHenTra.ReadOnly = true;
            // 
            // colTongTien
            // 
            colTongTien.DataPropertyName = "TongTien";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N0";
            colTongTien.DefaultCellStyle = dataGridViewCellStyle6;
            colTongTien.FillWeight = 65F;
            colTongTien.HeaderText = "Tổng tiền";
            colTongTien.MinimumWidth = 88;
            colTongTien.Name = "colTongTien";
            colTongTien.ReadOnly = true;
            // 
            // colConLai
            // 
            colConLai.DataPropertyName = "ConLai";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "N0";
            colConLai.DefaultCellStyle = dataGridViewCellStyle7;
            colConLai.FillWeight = 65F;
            colConLai.HeaderText = "Còn lại";
            colConLai.MinimumWidth = 85;
            colConLai.Name = "colConLai";
            colConLai.ReadOnly = true;
            // 
            // colTrangThai
            // 
            colTrangThai.DataPropertyName = "TrangThai";
            colTrangThai.FillWeight = 78F;
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.MinimumWidth = 105;
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // grpDichVu
            // 
            grpDichVu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpDichVu.BackColor = Color.White;
            grpDichVu.Controls.Add(dgvChiTiet);
            grpDichVu.ForeColor = Color.FromArgb(30, 41, 59);
            grpDichVu.Location = new Point(14, 374);
            grpDichVu.Name = "grpDichVu";
            grpDichVu.Size = new Size(448, 312);
            grpDichVu.TabIndex = 2;
            grpDichVu.TabStop = false;
            grpDichVu.Text = "Dịch vụ của đơn";
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.AllowUserToResizeRows = false;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(248, 250, 252);
            dgvChiTiet.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
            dgvChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.BackgroundColor = Color.White;
            dgvChiTiet.BorderStyle = BorderStyle.FixedSingle;
            dgvChiTiet.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle9.ForeColor = Color.White;
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle9.SelectionForeColor = Color.White;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvChiTiet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgvChiTiet.ColumnHeadersHeight = 34;
            dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colTenDichVu, colSoLuong, colDonGia, colThanhTien });
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = Color.White;
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle10.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle10.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            dgvChiTiet.DefaultCellStyle = dataGridViewCellStyle10;
            dgvChiTiet.EnableHeadersVisualStyles = false;
            dgvChiTiet.GridColor = Color.FromArgb(226, 232, 240);
            dgvChiTiet.Location = new Point(14, 28);
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowTemplate.Height = 30;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(420, 270);
            dgvChiTiet.TabIndex = 0;
            // 
            // colTenDichVu
            // 
            colTenDichVu.DataPropertyName = "DichVu";
            colTenDichVu.FillWeight = 155F;
            colTenDichVu.HeaderText = "Dịch vụ";
            colTenDichVu.MinimumWidth = 145;
            colTenDichVu.Name = "colTenDichVu";
            colTenDichVu.ReadOnly = true;
            // 
            // colSoLuong
            // 
            colSoLuong.DataPropertyName = "SoLuong";
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.Format = "0.#";
            colSoLuong.DefaultCellStyle = dataGridViewCellStyle11;
            colSoLuong.FillWeight = 40F;
            colSoLuong.HeaderText = "SL";
            colSoLuong.MinimumWidth = 44;
            colSoLuong.Name = "colSoLuong";
            colSoLuong.ReadOnly = true;
            // 
            // colDonGia
            // 
            colDonGia.DataPropertyName = "DonGia";
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle12.Format = "N0";
            colDonGia.DefaultCellStyle = dataGridViewCellStyle12;
            colDonGia.FillWeight = 75F;
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.MinimumWidth = 82;
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            // 
            // colThanhTien
            // 
            colThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle13.Format = "N0";
            colThanhTien.DefaultCellStyle = dataGridViewCellStyle13;
            colThanhTien.FillWeight = 88F;
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.MinimumWidth = 96;
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            // 
            // grpDoGiat
            // 
            grpDoGiat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpDoGiat.BackColor = Color.White;
            grpDoGiat.Controls.Add(dgvDoGiat);
            grpDoGiat.ForeColor = Color.FromArgb(30, 41, 59);
            grpDoGiat.Location = new Point(474, 374);
            grpDoGiat.Name = "grpDoGiat";
            grpDoGiat.Size = new Size(546, 312);
            grpDoGiat.TabIndex = 3;
            grpDoGiat.TabStop = false;
            grpDoGiat.Text = "Món đồ (giữ Ctrl để chọn nhiều)";
            // 
            // dgvDoGiat
            // 
            dgvDoGiat.AllowUserToAddRows = false;
            dgvDoGiat.AllowUserToDeleteRows = false;
            dgvDoGiat.AllowUserToResizeRows = false;
            dataGridViewCellStyle14.BackColor = Color.FromArgb(248, 250, 252);
            dgvDoGiat.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle14;
            dgvDoGiat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDoGiat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoGiat.BackgroundColor = Color.White;
            dgvDoGiat.BorderStyle = BorderStyle.FixedSingle;
            dgvDoGiat.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle15.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle15.ForeColor = Color.White;
            dataGridViewCellStyle15.SelectionBackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle15.SelectionForeColor = Color.White;
            dataGridViewCellStyle15.WrapMode = DataGridViewTriState.False;
            dgvDoGiat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle15;
            dgvDoGiat.ColumnHeadersHeight = 34;
            dgvDoGiat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDoGiat.Columns.AddRange(new DataGridViewColumn[] { colMaDo, colMoTa, colTinhTrang, colTrangThaiDo });
            dataGridViewCellStyle16.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = Color.White;
            dataGridViewCellStyle16.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle16.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle16.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle16.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle16.WrapMode = DataGridViewTriState.False;
            dgvDoGiat.DefaultCellStyle = dataGridViewCellStyle16;
            dgvDoGiat.EnableHeadersVisualStyles = false;
            dgvDoGiat.GridColor = Color.FromArgb(226, 232, 240);
            dgvDoGiat.Location = new Point(14, 28);
            dgvDoGiat.MultiSelect = true;
            dgvDoGiat.Name = "dgvDoGiat";
            dgvDoGiat.ReadOnly = true;
            dgvDoGiat.RowHeadersVisible = false;
            dgvDoGiat.RowTemplate.Height = 30;
            dgvDoGiat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoGiat.Size = new Size(518, 270);
            dgvDoGiat.TabIndex = 0;
            // 
            // colMaDo
            // 
            colMaDo.DataPropertyName = "MaDo";
            colMaDo.FillWeight = 126F;
            colMaDo.HeaderText = "Mã đồ";
            colMaDo.MinimumWidth = 140;
            colMaDo.Name = "colMaDo";
            colMaDo.ReadOnly = true;
            // 
            // colMoTa
            // 
            colMoTa.DataPropertyName = "MoTa";
            colMoTa.FillWeight = 144F;
            colMoTa.HeaderText = "Mô tả";
            colMoTa.MinimumWidth = 155;
            colMoTa.Name = "colMoTa";
            colMoTa.ReadOnly = true;
            // 
            // colTinhTrang
            // 
            colTinhTrang.DataPropertyName = "TinhTrang";
            colTinhTrang.FillWeight = 90F;
            colTinhTrang.HeaderText = "Tình trạng";
            colTinhTrang.MinimumWidth = 95;
            colTinhTrang.Name = "colTinhTrang";
            colTinhTrang.ReadOnly = true;
            // 
            // colTrangThaiDo
            // 
            colTrangThaiDo.DataPropertyName = "TrangThai";
            colTrangThaiDo.FillWeight = 90F;
            colTrangThaiDo.HeaderText = "Trạng thái";
            colTrangThaiDo.MinimumWidth = 96;
            colTrangThaiDo.Name = "colTrangThaiDo";
            colTrangThaiDo.ReadOnly = true;
            // 
            // btnBatDau
            // 
            btnBatDau.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBatDau.BackColor = Color.FromArgb(239, 246, 255);
            btnBatDau.Cursor = Cursors.Hand;
            btnBatDau.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnBatDau.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 234, 254);
            btnBatDau.FlatStyle = FlatStyle.Flat;
            btnBatDau.ForeColor = Color.FromArgb(29, 78, 216);
            btnBatDau.Location = new Point(1030, 382);
            btnBatDau.Name = "btnBatDau";
            btnBatDau.Size = new Size(156, 40);
            btnBatDau.TabIndex = 4;
            btnBatDau.Text = "Bắt đầu giặt";
            btnBatDau.UseVisualStyleBackColor = false;
            btnBatDau.Click += btnBatDau_Click;
            // 
            // btnXongMon
            // 
            btnXongMon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXongMon.BackColor = Color.White;
            btnXongMon.Cursor = Cursors.Hand;
            btnXongMon.FlatAppearance.BorderColor = Color.FromArgb(134, 239, 172);
            btnXongMon.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 253, 244);
            btnXongMon.FlatStyle = FlatStyle.Flat;
            btnXongMon.ForeColor = Color.FromArgb(21, 128, 61);
            btnXongMon.Location = new Point(1030, 430);
            btnXongMon.Name = "btnXongMon";
            btnXongMon.Size = new Size(156, 40);
            btnXongMon.TabIndex = 5;
            btnXongMon.Text = "Xong món chọn";
            btnXongMon.UseVisualStyleBackColor = false;
            btnXongMon.Click += btnXongMon_Click;
            // 
            // btnXongHet
            // 
            btnXongHet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXongHet.BackColor = Color.White;
            btnXongHet.Cursor = Cursors.Hand;
            btnXongHet.FlatAppearance.BorderColor = Color.FromArgb(134, 239, 172);
            btnXongHet.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 253, 244);
            btnXongHet.FlatStyle = FlatStyle.Flat;
            btnXongHet.ForeColor = Color.FromArgb(21, 128, 61);
            btnXongHet.Location = new Point(1030, 478);
            btnXongHet.Name = "btnXongHet";
            btnXongHet.Size = new Size(156, 40);
            btnXongHet.TabIndex = 6;
            btnXongHet.Text = "Xong cả đơn";
            btnXongHet.UseVisualStyleBackColor = false;
            btnXongHet.Click += btnXongHet_Click;
            // 
            // btnHuyDon
            // 
            btnHuyDon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHuyDon.BackColor = Color.White;
            btnHuyDon.Cursor = Cursors.Hand;
            btnHuyDon.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            btnHuyDon.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
            btnHuyDon.FlatStyle = FlatStyle.Flat;
            btnHuyDon.ForeColor = Color.FromArgb(185, 28, 28);
            btnHuyDon.Location = new Point(1030, 526);
            btnHuyDon.Name = "btnHuyDon";
            btnHuyDon.Size = new Size(156, 40);
            btnHuyDon.TabIndex = 7;
            btnHuyDon.Text = "Hủy đơn";
            btnHuyDon.UseVisualStyleBackColor = false;
            btnHuyDon.Click += btnHuyDon_Click;
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThoat.BackColor = Color.White;
            btnThoat.Cursor = Cursors.Hand;
            btnThoat.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            btnThoat.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.ForeColor = Color.FromArgb(185, 28, 28);
            btnThoat.Location = new Point(1030, 574);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(156, 40);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // frmXuLyDon
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            CancelButton = btnThoat;
            ClientSize = new Size(1200, 700);
            Controls.Add(lblTieuDe);
            Controls.Add(grpDanhSach);
            Controls.Add(grpDichVu);
            Controls.Add(grpDoGiat);
            Controls.Add(btnBatDau);
            Controls.Add(btnXongMon);
            Controls.Add(btnXongHet);
            Controls.Add(btnHuyDon);
            Controls.Add(btnThoat);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(30, 41, 59);
            MinimumSize = new Size(1120, 620);
            Name = "frmXuLyDon";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Theo dõi và xử lý đơn giặt";
            Load += frmXuLyDon_Load;
            grpDanhSach.ResumeLayout(false);
            grpDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonGiat).EndInit();
            grpDichVu.ResumeLayout(false);
            grpDichVu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            grpDoGiat.ResumeLayout(false);
            grpDoGiat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoGiat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpDanhSach;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Label lblLocTrangThai;
        private ComboBox cboLocTrangThai;
        private Label lblTong;
        private DataGridView dgvDonGiat;
        private GroupBox grpDichVu;
        private DataGridView dgvChiTiet;
        private GroupBox grpDoGiat;
        private DataGridView dgvDoGiat;
        private Button btnBatDau;
        private Button btnXongMon;
        private Button btnXongHet;
        private Button btnHuyDon;
        private Button btnThoat;
        private DataGridViewTextBoxColumn colMaDon;
        private DataGridViewTextBoxColumn colKhach;
        private DataGridViewTextBoxColumn colNhanVien;
        private DataGridViewTextBoxColumn colNgayNhan;
        private DataGridViewTextBoxColumn colNgayHenTra;
        private DataGridViewTextBoxColumn colTongTien;
        private DataGridViewTextBoxColumn colConLai;
        private DataGridViewTextBoxColumn colTrangThai;
        private DataGridViewTextBoxColumn colTenDichVu;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colThanhTien;
        private DataGridViewTextBoxColumn colMaDo;
        private DataGridViewTextBoxColumn colMoTa;
        private DataGridViewTextBoxColumn colTinhTrang;
        private DataGridViewTextBoxColumn colTrangThaiDo;
    }
}
