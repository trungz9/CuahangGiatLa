namespace QuanLyGiatLa.View.Forms
{
    partial class frmDichVu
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
            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            lblLoai = new Label();
            cboLoai = new ComboBox();
            lblMaDichVu = new Label();
            txtMaDichVu = new TextBox();
            lblTenDichVu = new Label();
            txtTenDichVu = new TextBox();
            lblDonViTinh = new Label();
            cboDonViTinh = new ComboBox();
            lblDonGia = new Label();
            txtDonGia = new TextBox();
            lblSoGio = new Label();
            txtSoGio = new TextBox();
            btnMoi = new Button();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnNhapExcel = new Button();
            btnXuatExcel = new Button();
            btnThoat = new Button();
            grpDanhSach = new GroupBox();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblLocLoai = new Label();
            cboLocLoai = new ComboBox();
            lblTong = new Label();
            dgvDichVu = new DataGridView();
            colMaDichVu = new DataGridViewTextBoxColumn();
            colTenDichVu = new DataGridViewTextBoxColumn();
            colDonViTinh = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colSoGio = new DataGridViewTextBoxColumn();
            colLoai = new DataGridViewTextBoxColumn();
            grpThongTin.SuspendLayout();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).BeginInit();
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
            lblTieuDe.Size = new Size(980, 48);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ DỊCH VỤ GIẶT LÀ";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTin
            // 
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.BackColor = Color.White;
            grpThongTin.Controls.Add(lblLoai);
            grpThongTin.Controls.Add(cboLoai);
            grpThongTin.Controls.Add(lblMaDichVu);
            grpThongTin.Controls.Add(txtMaDichVu);
            grpThongTin.Controls.Add(lblTenDichVu);
            grpThongTin.Controls.Add(txtTenDichVu);
            grpThongTin.Controls.Add(lblDonViTinh);
            grpThongTin.Controls.Add(cboDonViTinh);
            grpThongTin.Controls.Add(lblDonGia);
            grpThongTin.Controls.Add(txtDonGia);
            grpThongTin.Controls.Add(lblSoGio);
            grpThongTin.Controls.Add(txtSoGio);
            grpThongTin.ForeColor = Color.FromArgb(30, 41, 59);
            grpThongTin.Location = new Point(14, 62);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(786, 296);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin dịch vụ";
            // 
            // lblLoai
            // 
            lblLoai.AutoSize = true;
            lblLoai.Location = new Point(18, 46);
            lblLoai.Name = "lblLoai";
            lblLoai.Size = new Size(88, 19);
            lblLoai.TabIndex = 0;
            lblLoai.Text = "Loại dịch vụ:";
            // 
            // cboLoai
            // 
            cboLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoai.FormattingEnabled = true;
            cboLoai.Location = new Point(122, 42);
            cboLoai.Name = "cboLoai";
            cboLoai.Size = new Size(270, 25);
            cboLoai.TabIndex = 1;
            // 
            // lblMaDichVu
            // 
            lblMaDichVu.AutoSize = true;
            lblMaDichVu.Location = new Point(18, 96);
            lblMaDichVu.Name = "lblMaDichVu";
            lblMaDichVu.Size = new Size(83, 19);
            lblMaDichVu.TabIndex = 2;
            lblMaDichVu.Text = "Mã dịch vụ:";
            // 
            // txtMaDichVu
            // 
            txtMaDichVu.CharacterCasing = CharacterCasing.Upper;
            txtMaDichVu.Location = new Point(122, 92);
            txtMaDichVu.MaxLength = 20;
            txtMaDichVu.Name = "txtMaDichVu";
            txtMaDichVu.Size = new Size(270, 25);
            txtMaDichVu.TabIndex = 3;
            // 
            // lblTenDichVu
            // 
            lblTenDichVu.AutoSize = true;
            lblTenDichVu.Location = new Point(18, 146);
            lblTenDichVu.Name = "lblTenDichVu";
            lblTenDichVu.Size = new Size(85, 19);
            lblTenDichVu.TabIndex = 4;
            lblTenDichVu.Text = "Tên dịch vụ:";
            // 
            // txtTenDichVu
            // 
            txtTenDichVu.Location = new Point(122, 142);
            txtTenDichVu.MaxLength = 150;
            txtTenDichVu.Name = "txtTenDichVu";
            txtTenDichVu.Size = new Size(290, 25);
            txtTenDichVu.TabIndex = 5;
            // 
            // lblDonViTinh
            // 
            lblDonViTinh.AutoSize = true;
            lblDonViTinh.Location = new Point(444, 46);
            lblDonViTinh.Name = "lblDonViTinh";
            lblDonViTinh.Size = new Size(82, 19);
            lblDonViTinh.TabIndex = 6;
            lblDonViTinh.Text = "Đơn vị tính:";
            // 
            // cboDonViTinh
            // 
            cboDonViTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDonViTinh.FormattingEnabled = true;
            cboDonViTinh.Location = new Point(562, 42);
            cboDonViTinh.Name = "cboDonViTinh";
            cboDonViTinh.Size = new Size(202, 25);
            cboDonViTinh.TabIndex = 7;
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(444, 96);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(84, 19);
            lblDonGia.TabIndex = 8;
            lblDonGia.Text = "Đơn giá (đ):";
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(562, 92);
            txtDonGia.MaxLength = 15;
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(202, 25);
            txtDonGia.TabIndex = 9;
            // 
            // lblSoGio
            // 
            lblSoGio.AutoSize = true;
            lblSoGio.Location = new Point(444, 146);
            lblSoGio.Name = "lblSoGio";
            lblSoGio.Size = new Size(92, 19);
            lblSoGio.TabIndex = 10;
            lblSoGio.Text = "Số giờ xử lý:";
            // 
            // txtSoGio
            // 
            txtSoGio.Location = new Point(562, 142);
            txtSoGio.MaxLength = 3;
            txtSoGio.Name = "txtSoGio";
            txtSoGio.Size = new Size(202, 25);
            txtSoGio.TabIndex = 11;
            // 
            // btnMoi
            // 
            btnMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMoi.BackColor = Color.FromArgb(239, 246, 255);
            btnMoi.Cursor = Cursors.Hand;
            btnMoi.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnMoi.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 234, 254);
            btnMoi.FlatStyle = FlatStyle.Flat;
            btnMoi.ForeColor = Color.FromArgb(29, 78, 216);
            btnMoi.Location = new Point(816, 68);
            btnMoi.Name = "btnMoi";
            btnMoi.Size = new Size(150, 36);
            btnMoi.TabIndex = 2;
            btnMoi.Text = "Mới";
            btnMoi.UseVisualStyleBackColor = false;
            btnMoi.Click += btnMoi_Click;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThem.BackColor = Color.White;
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderColor = Color.FromArgb(134, 239, 172);
            btnThem.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 253, 244);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = Color.FromArgb(21, 128, 61);
            btnThem.Location = new Point(816, 110);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(150, 36);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSua.BackColor = Color.White;
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
            btnSua.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 247, 237);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = Color.FromArgb(180, 83, 9);
            btnSua.Location = new Point(816, 152);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(150, 36);
            btnSua.TabIndex = 4;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXoa.BackColor = Color.White;
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            btnXoa.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = Color.FromArgb(185, 28, 28);
            btnXoa.Location = new Point(816, 194);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(150, 36);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnNhapExcel
            // 
            btnNhapExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNhapExcel.BackColor = Color.White;
            btnNhapExcel.Cursor = Cursors.Hand;
            btnNhapExcel.FlatAppearance.BorderColor = Color.FromArgb(134, 239, 172);
            btnNhapExcel.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 253, 244);
            btnNhapExcel.FlatStyle = FlatStyle.Flat;
            btnNhapExcel.ForeColor = Color.FromArgb(21, 128, 61);
            btnNhapExcel.Location = new Point(816, 236);
            btnNhapExcel.Name = "btnNhapExcel";
            btnNhapExcel.Size = new Size(150, 36);
            btnNhapExcel.TabIndex = 6;
            btnNhapExcel.Text = "Nhập Excel";
            btnNhapExcel.UseVisualStyleBackColor = false;
            btnNhapExcel.Click += btnNhapExcel_Click;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXuatExcel.BackColor = Color.White;
            btnXuatExcel.Cursor = Cursors.Hand;
            btnXuatExcel.FlatAppearance.BorderColor = Color.FromArgb(134, 239, 172);
            btnXuatExcel.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 253, 244);
            btnXuatExcel.FlatStyle = FlatStyle.Flat;
            btnXuatExcel.ForeColor = Color.FromArgb(21, 128, 61);
            btnXuatExcel.Location = new Point(816, 278);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(150, 36);
            btnXuatExcel.TabIndex = 7;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = false;
            btnXuatExcel.Click += btnXuatExcel_Click;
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
            btnThoat.Location = new Point(816, 320);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(150, 36);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpDanhSach.BackColor = Color.White;
            grpDanhSach.Controls.Add(lblTimKiem);
            grpDanhSach.Controls.Add(txtTimKiem);
            grpDanhSach.Controls.Add(lblLocLoai);
            grpDanhSach.Controls.Add(cboLocLoai);
            grpDanhSach.Controls.Add(lblTong);
            grpDanhSach.Controls.Add(dgvDichVu);
            grpDanhSach.ForeColor = Color.FromArgb(30, 41, 59);
            grpDanhSach.Location = new Point(14, 370);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(952, 336);
            grpDanhSach.TabIndex = 9;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách dịch vụ";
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
            txtTimKiem.PlaceholderText = "Mã hoặc tên dịch vụ";
            txtTimKiem.Size = new Size(280, 25);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // lblLocLoai
            // 
            lblLocLoai.AutoSize = true;
            lblLocLoai.Location = new Point(392, 32);
            lblLocLoai.Name = "lblLocLoai";
            lblLocLoai.Size = new Size(37, 19);
            lblLocLoai.TabIndex = 2;
            lblLocLoai.Text = "Loại:";
            // 
            // cboLocLoai
            // 
            cboLocLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocLoai.FormattingEnabled = true;
            cboLocLoai.Location = new Point(436, 29);
            cboLocLoai.Name = "cboLocLoai";
            cboLocLoai.Size = new Size(210, 25);
            cboLocLoai.TabIndex = 3;
            cboLocLoai.SelectedIndexChanged += cboLocLoai_SelectedIndexChanged;
            // 
            // lblTong
            // 
            lblTong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTong.ForeColor = Color.FromArgb(30, 64, 175);
            lblTong.Location = new Point(778, 30);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(160, 24);
            lblTong.TabIndex = 4;
            lblTong.Text = "Tổng: 0";
            lblTong.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvDichVu
            // 
            dgvDichVu.AllowUserToAddRows = false;
            dgvDichVu.AllowUserToDeleteRows = false;
            dgvDichVu.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvDichVu.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvDichVu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDichVu.BackgroundColor = Color.White;
            dgvDichVu.BorderStyle = BorderStyle.FixedSingle;
            dgvDichVu.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvDichVu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvDichVu.ColumnHeadersHeight = 34;
            dgvDichVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDichVu.Columns.AddRange(new DataGridViewColumn[] { colMaDichVu, colTenDichVu, colDonViTinh, colDonGia, colSoGio, colLoai });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvDichVu.DefaultCellStyle = dataGridViewCellStyle3;
            dgvDichVu.EnableHeadersVisualStyles = false;
            dgvDichVu.GridColor = Color.FromArgb(226, 232, 240);
            dgvDichVu.Location = new Point(14, 64);
            dgvDichVu.MultiSelect = false;
            dgvDichVu.Name = "dgvDichVu";
            dgvDichVu.ReadOnly = true;
            dgvDichVu.RowHeadersVisible = false;
            dgvDichVu.RowTemplate.Height = 30;
            dgvDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDichVu.Size = new Size(924, 258);
            dgvDichVu.TabIndex = 5;
            dgvDichVu.SelectionChanged += dgvDichVu_SelectionChanged;
            // 
            // colMaDichVu
            // 
            colMaDichVu.DataPropertyName = "MaDichVu";
            colMaDichVu.FillWeight = 65F;
            colMaDichVu.HeaderText = "Mã dịch vụ";
            colMaDichVu.MinimumWidth = 95;
            colMaDichVu.Name = "colMaDichVu";
            colMaDichVu.ReadOnly = true;
            // 
            // colTenDichVu
            // 
            colTenDichVu.DataPropertyName = "TenDichVu";
            colTenDichVu.FillWeight = 155F;
            colTenDichVu.HeaderText = "Tên dịch vụ";
            colTenDichVu.MinimumWidth = 200;
            colTenDichVu.Name = "colTenDichVu";
            colTenDichVu.ReadOnly = true;
            // 
            // colDonViTinh
            // 
            colDonViTinh.DataPropertyName = "DonViTinh";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDonViTinh.DefaultCellStyle = dataGridViewCellStyle4;
            colDonViTinh.FillWeight = 55F;
            colDonViTinh.HeaderText = "Đơn vị";
            colDonViTinh.MinimumWidth = 75;
            colDonViTinh.Name = "colDonViTinh";
            colDonViTinh.ReadOnly = true;
            // 
            // colDonGia
            // 
            colDonGia.DataPropertyName = "DonGia";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N0";
            colDonGia.DefaultCellStyle = dataGridViewCellStyle5;
            colDonGia.FillWeight = 75F;
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.MinimumWidth = 95;
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            // 
            // colSoGio
            // 
            colSoGio.DataPropertyName = "SoGioXuLy";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoGio.DefaultCellStyle = dataGridViewCellStyle6;
            colSoGio.FillWeight = 75F;
            colSoGio.HeaderText = "Số giờ xử lý";
            colSoGio.MinimumWidth = 105;
            colSoGio.Name = "colSoGio";
            colSoGio.ReadOnly = true;
            // 
            // colLoai
            // 
            colLoai.DataPropertyName = "LoaiDichVu";
            colLoai.FillWeight = 115F;
            colLoai.HeaderText = "Loại dịch vụ";
            colLoai.MinimumWidth = 150;
            colLoai.Name = "colLoai";
            colLoai.ReadOnly = true;
            // 
            // frmDichVu
            // 
            AcceptButton = btnThem;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            CancelButton = btnThoat;
            ClientSize = new Size(980, 720);
            Controls.Add(lblTieuDe);
            Controls.Add(grpThongTin);
            Controls.Add(btnMoi);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnNhapExcel);
            Controls.Add(btnXuatExcel);
            Controls.Add(btnThoat);
            Controls.Add(grpDanhSach);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(30, 41, 59);
            MinimumSize = new Size(980, 580);
            Name = "frmDichVu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý dịch vụ";
            Load += frmDichVu_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            grpDanhSach.ResumeLayout(false);
            grpDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpThongTin;
        private Label lblLoai;
        private ComboBox cboLoai;
        private Label lblMaDichVu;
        private TextBox txtMaDichVu;
        private Label lblTenDichVu;
        private TextBox txtTenDichVu;
        private Label lblDonViTinh;
        private ComboBox cboDonViTinh;
        private Label lblDonGia;
        private TextBox txtDonGia;
        private Label lblSoGio;
        private TextBox txtSoGio;
        private Button btnMoi;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnNhapExcel;
        private Button btnXuatExcel;
        private Button btnThoat;
        private GroupBox grpDanhSach;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Label lblLocLoai;
        private ComboBox cboLocLoai;
        private Label lblTong;
        private DataGridView dgvDichVu;
        private DataGridViewTextBoxColumn colMaDichVu;
        private DataGridViewTextBoxColumn colTenDichVu;
        private DataGridViewTextBoxColumn colDonViTinh;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colSoGio;
        private DataGridViewTextBoxColumn colLoai;
    }
}
