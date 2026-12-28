namespace QuanLyGiatLa.View.Forms
{
    partial class frmNhanDo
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
            lblTieuDe = new Label();
            grpDon = new GroupBox();
            lblKhach = new Label();
            cboKhach = new ComboBox();
            lblHang = new Label();
            lblNhanVien = new Label();
            cboNhanVien = new ComboBox();
            lblGhiChu = new Label();
            txtGhiChu = new TextBox();
            lblNgayHenTra = new Label();
            dtpNgayHenTra = new DateTimePicker();
            grpDichVu = new GroupBox();
            lblDichVu = new Label();
            cboDichVu = new ComboBox();
            lblSoLuong = new Label();
            nudSoLuong = new NumericUpDown();
            btnThemDichVu = new Button();
            btnBoDichVu = new Button();
            dgvDichVu = new DataGridView();
            colTenDichVu = new DataGridViewTextBoxColumn();
            colDonVi = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            grpDoGiat = new GroupBox();
            lblMoTa = new Label();
            txtMoTa = new TextBox();
            lblTinhTrang = new Label();
            txtTinhTrang = new TextBox();
            btnThemDo = new Button();
            btnBoDo = new Button();
            dgvDoGiat = new DataGridView();
            colMoTa = new DataGridViewTextBoxColumn();
            colTinhTrang = new DataGridViewTextBoxColumn();
            grpThanhToan = new GroupBox();
            lblTienDichVu = new Label();
            lblTienDichVuGiaTri = new Label();
            lblGiamGia = new Label();
            lblGiamGiaGiaTri = new Label();
            lblTongTien = new Label();
            lblTongTienGiaTri = new Label();
            lblTraTruoc = new Label();
            txtTraTruoc = new TextBox();
            lblHinhThuc = new Label();
            cboHinhThuc = new ComboBox();
            btnMoi = new Button();
            btnLapDon = new Button();
            btnThoat = new Button();
            grpDon.SuspendLayout();
            grpDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).BeginInit();
            grpDoGiat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoGiat).BeginInit();
            grpThanhToan.SuspendLayout();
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
            lblTieuDe.Size = new Size(1180, 48);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "NHẬN ĐỒ - LẬP ĐƠN GIẶT";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpDon
            // 
            grpDon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpDon.BackColor = Color.White;
            grpDon.Controls.Add(lblKhach);
            grpDon.Controls.Add(cboKhach);
            grpDon.Controls.Add(lblHang);
            grpDon.Controls.Add(lblNhanVien);
            grpDon.Controls.Add(cboNhanVien);
            grpDon.Controls.Add(lblGhiChu);
            grpDon.Controls.Add(txtGhiChu);
            grpDon.Controls.Add(lblNgayHenTra);
            grpDon.Controls.Add(dtpNgayHenTra);
            grpDon.ForeColor = Color.FromArgb(30, 41, 59);
            grpDon.Location = new Point(14, 60);
            grpDon.Name = "grpDon";
            grpDon.Size = new Size(1152, 114);
            grpDon.TabIndex = 1;
            grpDon.TabStop = false;
            grpDon.Text = "Thông tin đơn";
            // 
            // lblKhach
            // 
            lblKhach.AutoSize = true;
            lblKhach.Location = new Point(16, 33);
            lblKhach.Name = "lblKhach";
            lblKhach.Size = new Size(84, 19);
            lblKhach.TabIndex = 0;
            lblKhach.Text = "Khách hàng:";
            // 
            // cboKhach
            // 
            cboKhach.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboKhach.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboKhach.FormattingEnabled = true;
            cboKhach.Location = new Point(118, 30);
            cboKhach.Name = "cboKhach";
            cboKhach.Size = new Size(340, 25);
            cboKhach.TabIndex = 1;
            cboKhach.SelectedIndexChanged += cboKhach_SelectedIndexChanged;
            // 
            // lblHang
            // 
            lblHang.AutoSize = true;
            lblHang.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblHang.ForeColor = Color.FromArgb(29, 78, 216);
            lblHang.Location = new Point(474, 33);
            lblHang.Name = "lblHang";
            lblHang.Size = new Size(116, 17);
            lblHang.TabIndex = 2;
            lblHang.Text = "Chưa chọn khách";
            // 
            // lblNhanVien
            // 
            lblNhanVien.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNhanVien.AutoSize = true;
            lblNhanVien.Location = new Point(804, 33);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(109, 19);
            lblNhanVien.TabIndex = 3;
            lblNhanVien.Text = "Nhân viên nhận:";
            // 
            // cboNhanVien
            // 
            cboNhanVien.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(924, 30);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(210, 25);
            cboNhanVien.TabIndex = 4;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Location = new Point(16, 75);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(59, 19);
            lblGhiChu.TabIndex = 5;
            lblGhiChu.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtGhiChu.Location = new Point(118, 72);
            txtGhiChu.MaxLength = 200;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(660, 25);
            txtGhiChu.TabIndex = 6;
            // 
            // lblNgayHenTra
            // 
            lblNgayHenTra.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNgayHenTra.AutoSize = true;
            lblNgayHenTra.Location = new Point(804, 75);
            lblNgayHenTra.Name = "lblNgayHenTra";
            lblNgayHenTra.Size = new Size(59, 19);
            lblNgayHenTra.TabIndex = 7;
            lblNgayHenTra.Text = "Hẹn trả:";
            // 
            // dtpNgayHenTra
            // 
            dtpNgayHenTra.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpNgayHenTra.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpNgayHenTra.Format = DateTimePickerFormat.Custom;
            dtpNgayHenTra.Location = new Point(924, 72);
            dtpNgayHenTra.Name = "dtpNgayHenTra";
            dtpNgayHenTra.Size = new Size(210, 25);
            dtpNgayHenTra.TabIndex = 8;
            // 
            // grpDichVu
            // 
            grpDichVu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpDichVu.BackColor = Color.White;
            grpDichVu.Controls.Add(lblDichVu);
            grpDichVu.Controls.Add(cboDichVu);
            grpDichVu.Controls.Add(lblSoLuong);
            grpDichVu.Controls.Add(nudSoLuong);
            grpDichVu.Controls.Add(btnThemDichVu);
            grpDichVu.Controls.Add(btnBoDichVu);
            grpDichVu.Controls.Add(dgvDichVu);
            grpDichVu.ForeColor = Color.FromArgb(30, 41, 59);
            grpDichVu.Location = new Point(14, 184);
            grpDichVu.Name = "grpDichVu";
            grpDichVu.Size = new Size(584, 344);
            grpDichVu.TabIndex = 2;
            grpDichVu.TabStop = false;
            grpDichVu.Text = "Dịch vụ";
            // 
            // lblDichVu
            // 
            lblDichVu.AutoSize = true;
            lblDichVu.Location = new Point(14, 33);
            lblDichVu.Name = "lblDichVu";
            lblDichVu.Size = new Size(58, 19);
            lblDichVu.TabIndex = 0;
            lblDichVu.Text = "Dịch vụ:";
            // 
            // cboDichVu
            // 
            cboDichVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDichVu.FormattingEnabled = true;
            cboDichVu.Location = new Point(92, 30);
            cboDichVu.Name = "cboDichVu";
            cboDichVu.Size = new Size(478, 25);
            cboDichVu.TabIndex = 1;
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(14, 73);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(68, 19);
            lblSoLuong.TabIndex = 2;
            lblSoLuong.Text = "Số lượng:";
            // 
            // nudSoLuong
            // 
            nudSoLuong.DecimalPlaces = 1;
            nudSoLuong.Location = new Point(92, 70);
            nudSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(104, 25);
            nudSoLuong.TabIndex = 3;
            nudSoLuong.TextAlign = HorizontalAlignment.Right;
            nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnThemDichVu
            // 
            btnThemDichVu.BackColor = Color.White;
            btnThemDichVu.Cursor = Cursors.Hand;
            btnThemDichVu.FlatAppearance.BorderColor = Color.FromArgb(134, 239, 172);
            btnThemDichVu.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 253, 244);
            btnThemDichVu.FlatStyle = FlatStyle.Flat;
            btnThemDichVu.ForeColor = Color.FromArgb(21, 128, 61);
            btnThemDichVu.Location = new Point(212, 66);
            btnThemDichVu.Name = "btnThemDichVu";
            btnThemDichVu.Size = new Size(116, 32);
            btnThemDichVu.TabIndex = 4;
            btnThemDichVu.Text = "Thêm";
            btnThemDichVu.UseVisualStyleBackColor = false;
            btnThemDichVu.Click += btnThemDichVu_Click;
            // 
            // btnBoDichVu
            // 
            btnBoDichVu.BackColor = Color.White;
            btnBoDichVu.Cursor = Cursors.Hand;
            btnBoDichVu.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBoDichVu.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnBoDichVu.FlatStyle = FlatStyle.Flat;
            btnBoDichVu.ForeColor = Color.FromArgb(71, 85, 105);
            btnBoDichVu.Location = new Point(336, 66);
            btnBoDichVu.Name = "btnBoDichVu";
            btnBoDichVu.Size = new Size(116, 32);
            btnBoDichVu.TabIndex = 5;
            btnBoDichVu.Text = "Bỏ dòng";
            btnBoDichVu.UseVisualStyleBackColor = false;
            btnBoDichVu.Click += btnBoDichVu_Click;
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
            dgvDichVu.Columns.AddRange(new DataGridViewColumn[] { colTenDichVu, colDonVi, colSoLuong, colDonGia, colThanhTien });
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
            dgvDichVu.Location = new Point(14, 108);
            dgvDichVu.MultiSelect = false;
            dgvDichVu.Name = "dgvDichVu";
            dgvDichVu.ReadOnly = true;
            dgvDichVu.RowHeadersVisible = false;
            dgvDichVu.RowTemplate.Height = 30;
            dgvDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDichVu.Size = new Size(556, 222);
            dgvDichVu.TabIndex = 6;
            // 
            // colTenDichVu
            // 
            colTenDichVu.DataPropertyName = "TenDichVu";
            colTenDichVu.FillWeight = 160F;
            colTenDichVu.HeaderText = "Dịch vụ";
            colTenDichVu.MinimumWidth = 170;
            colTenDichVu.Name = "colTenDichVu";
            colTenDichVu.ReadOnly = true;
            // 
            // colDonVi
            // 
            colDonVi.DataPropertyName = "DonViTinh";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDonVi.DefaultCellStyle = dataGridViewCellStyle4;
            colDonVi.FillWeight = 56F;
            colDonVi.HeaderText = "Đơn vị";
            colDonVi.MinimumWidth = 66;
            colDonVi.Name = "colDonVi";
            colDonVi.ReadOnly = true;
            // 
            // colSoLuong
            // 
            colSoLuong.DataPropertyName = "SoLuong";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Format = "0.#";
            colSoLuong.DefaultCellStyle = dataGridViewCellStyle5;
            colSoLuong.FillWeight = 42F;
            colSoLuong.HeaderText = "SL";
            colSoLuong.MinimumWidth = 46;
            colSoLuong.Name = "colSoLuong";
            colSoLuong.ReadOnly = true;
            // 
            // colDonGia
            // 
            colDonGia.DataPropertyName = "DonGia";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N0";
            colDonGia.DefaultCellStyle = dataGridViewCellStyle6;
            colDonGia.FillWeight = 76F;
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.MinimumWidth = 86;
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            // 
            // colThanhTien
            // 
            colThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "N0";
            colThanhTien.DefaultCellStyle = dataGridViewCellStyle7;
            colThanhTien.FillWeight = 86F;
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.MinimumWidth = 98;
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            // 
            // grpDoGiat
            // 
            grpDoGiat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpDoGiat.BackColor = Color.White;
            grpDoGiat.Controls.Add(lblMoTa);
            grpDoGiat.Controls.Add(txtMoTa);
            grpDoGiat.Controls.Add(lblTinhTrang);
            grpDoGiat.Controls.Add(txtTinhTrang);
            grpDoGiat.Controls.Add(btnThemDo);
            grpDoGiat.Controls.Add(btnBoDo);
            grpDoGiat.Controls.Add(dgvDoGiat);
            grpDoGiat.ForeColor = Color.FromArgb(30, 41, 59);
            grpDoGiat.Location = new Point(610, 184);
            grpDoGiat.Name = "grpDoGiat";
            grpDoGiat.Size = new Size(556, 344);
            grpDoGiat.TabIndex = 3;
            grpDoGiat.TabStop = false;
            grpDoGiat.Text = "Món đồ khách gửi (mỗi món một thẻ)";
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Location = new Point(14, 33);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(50, 19);
            lblMoTa.TabIndex = 0;
            lblMoTa.Text = "Mô tả:";
            // 
            // txtMoTa
            // 
            txtMoTa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMoTa.Location = new Point(92, 30);
            txtMoTa.MaxLength = 100;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(450, 25);
            txtMoTa.TabIndex = 1;
            // 
            // lblTinhTrang
            // 
            lblTinhTrang.AutoSize = true;
            lblTinhTrang.Location = new Point(14, 73);
            lblTinhTrang.Name = "lblTinhTrang";
            lblTinhTrang.Size = new Size(73, 19);
            lblTinhTrang.TabIndex = 2;
            lblTinhTrang.Text = "Tình trạng:";
            // 
            // txtTinhTrang
            // 
            txtTinhTrang.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTinhTrang.Location = new Point(92, 70);
            txtTinhTrang.MaxLength = 100;
            txtTinhTrang.Name = "txtTinhTrang";
            txtTinhTrang.Size = new Size(204, 25);
            txtTinhTrang.TabIndex = 3;
            // 
            // btnThemDo
            // 
            btnThemDo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThemDo.BackColor = Color.White;
            btnThemDo.Cursor = Cursors.Hand;
            btnThemDo.FlatAppearance.BorderColor = Color.FromArgb(134, 239, 172);
            btnThemDo.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 253, 244);
            btnThemDo.FlatStyle = FlatStyle.Flat;
            btnThemDo.ForeColor = Color.FromArgb(21, 128, 61);
            btnThemDo.Location = new Point(306, 66);
            btnThemDo.Name = "btnThemDo";
            btnThemDo.Size = new Size(114, 32);
            btnThemDo.TabIndex = 4;
            btnThemDo.Text = "Thêm";
            btnThemDo.UseVisualStyleBackColor = false;
            btnThemDo.Click += btnThemDo_Click;
            // 
            // btnBoDo
            // 
            btnBoDo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBoDo.BackColor = Color.White;
            btnBoDo.Cursor = Cursors.Hand;
            btnBoDo.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBoDo.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnBoDo.FlatStyle = FlatStyle.Flat;
            btnBoDo.ForeColor = Color.FromArgb(71, 85, 105);
            btnBoDo.Location = new Point(428, 66);
            btnBoDo.Name = "btnBoDo";
            btnBoDo.Size = new Size(114, 32);
            btnBoDo.TabIndex = 5;
            btnBoDo.Text = "Bỏ dòng";
            btnBoDo.UseVisualStyleBackColor = false;
            btnBoDo.Click += btnBoDo_Click;
            // 
            // dgvDoGiat
            // 
            dgvDoGiat.AllowUserToAddRows = false;
            dgvDoGiat.AllowUserToDeleteRows = false;
            dgvDoGiat.AllowUserToResizeRows = false;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(248, 250, 252);
            dgvDoGiat.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
            dgvDoGiat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDoGiat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoGiat.BackgroundColor = Color.White;
            dgvDoGiat.BorderStyle = BorderStyle.FixedSingle;
            dgvDoGiat.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle9.ForeColor = Color.White;
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle9.SelectionForeColor = Color.White;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvDoGiat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgvDoGiat.ColumnHeadersHeight = 34;
            dgvDoGiat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDoGiat.Columns.AddRange(new DataGridViewColumn[] { colMoTa, colTinhTrang });
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = Color.White;
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle10.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle10.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            dgvDoGiat.DefaultCellStyle = dataGridViewCellStyle10;
            dgvDoGiat.EnableHeadersVisualStyles = false;
            dgvDoGiat.GridColor = Color.FromArgb(226, 232, 240);
            dgvDoGiat.Location = new Point(14, 108);
            dgvDoGiat.MultiSelect = false;
            dgvDoGiat.Name = "dgvDoGiat";
            dgvDoGiat.ReadOnly = true;
            dgvDoGiat.RowHeadersVisible = false;
            dgvDoGiat.RowTemplate.Height = 30;
            dgvDoGiat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoGiat.Size = new Size(528, 222);
            dgvDoGiat.TabIndex = 6;
            // 
            // colMoTa
            // 
            colMoTa.DataPropertyName = "MoTa";
            colMoTa.FillWeight = 125F;
            colMoTa.HeaderText = "Mô tả";
            colMoTa.MinimumWidth = 180;
            colMoTa.Name = "colMoTa";
            colMoTa.ReadOnly = true;
            // 
            // colTinhTrang
            // 
            colTinhTrang.DataPropertyName = "TinhTrang";
            colTinhTrang.FillWeight = 100F;
            colTinhTrang.HeaderText = "Tình trạng lúc nhận";
            colTinhTrang.MinimumWidth = 150;
            colTinhTrang.Name = "colTinhTrang";
            colTinhTrang.ReadOnly = true;
            // 
            // grpThanhToan
            // 
            grpThanhToan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpThanhToan.BackColor = Color.White;
            grpThanhToan.Controls.Add(lblTienDichVu);
            grpThanhToan.Controls.Add(lblTienDichVuGiaTri);
            grpThanhToan.Controls.Add(lblGiamGia);
            grpThanhToan.Controls.Add(lblGiamGiaGiaTri);
            grpThanhToan.Controls.Add(lblTongTien);
            grpThanhToan.Controls.Add(lblTongTienGiaTri);
            grpThanhToan.Controls.Add(lblTraTruoc);
            grpThanhToan.Controls.Add(txtTraTruoc);
            grpThanhToan.Controls.Add(lblHinhThuc);
            grpThanhToan.Controls.Add(cboHinhThuc);
            grpThanhToan.ForeColor = Color.FromArgb(30, 41, 59);
            grpThanhToan.Location = new Point(14, 538);
            grpThanhToan.Name = "grpThanhToan";
            grpThanhToan.Size = new Size(976, 148);
            grpThanhToan.TabIndex = 4;
            grpThanhToan.TabStop = false;
            grpThanhToan.Text = "Thanh toán";
            // 
            // lblTienDichVu
            // 
            lblTienDichVu.AutoSize = true;
            lblTienDichVu.Location = new Point(18, 32);
            lblTienDichVu.Name = "lblTienDichVu";
            lblTienDichVu.Size = new Size(88, 19);
            lblTienDichVu.TabIndex = 0;
            lblTienDichVu.Text = "Tiền dịch vụ:";
            // 
            // lblTienDichVuGiaTri
            // 
            lblTienDichVuGiaTri.AutoSize = true;
            lblTienDichVuGiaTri.Location = new Point(150, 32);
            lblTienDichVuGiaTri.Name = "lblTienDichVuGiaTri";
            lblTienDichVuGiaTri.Size = new Size(27, 19);
            lblTienDichVuGiaTri.TabIndex = 1;
            lblTienDichVuGiaTri.Text = "0 đ";
            // 
            // lblGiamGia
            // 
            lblGiamGia.AutoSize = true;
            lblGiamGia.Location = new Point(18, 68);
            lblGiamGia.Name = "lblGiamGia";
            lblGiamGia.Size = new Size(68, 19);
            lblGiamGia.TabIndex = 2;
            lblGiamGia.Text = "Giảm giá:";
            // 
            // lblGiamGiaGiaTri
            // 
            lblGiamGiaGiaTri.AutoSize = true;
            lblGiamGiaGiaTri.Location = new Point(150, 68);
            lblGiamGiaGiaTri.Name = "lblGiamGiaGiaTri";
            lblGiamGiaGiaTri.Size = new Size(27, 19);
            lblGiamGiaGiaTri.TabIndex = 3;
            lblGiamGiaGiaTri.Text = "0 đ";
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Location = new Point(18, 104);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(71, 19);
            lblTongTien.TabIndex = 4;
            lblTongTien.Text = "Tổng tiền:";
            // 
            // lblTongTienGiaTri
            // 
            lblTongTienGiaTri.AutoSize = true;
            lblTongTienGiaTri.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTongTienGiaTri.ForeColor = Color.FromArgb(220, 38, 38);
            lblTongTienGiaTri.Location = new Point(150, 100);
            lblTongTienGiaTri.Name = "lblTongTienGiaTri";
            lblTongTienGiaTri.Size = new Size(34, 23);
            lblTongTienGiaTri.TabIndex = 5;
            lblTongTienGiaTri.Text = "0 đ";
            // 
            // lblTraTruoc
            // 
            lblTraTruoc.AutoSize = true;
            lblTraTruoc.Location = new Point(450, 32);
            lblTraTruoc.Name = "lblTraTruoc";
            lblTraTruoc.Size = new Size(90, 19);
            lblTraTruoc.TabIndex = 6;
            lblTraTruoc.Text = "Trả trước (đ):";
            // 
            // txtTraTruoc
            // 
            txtTraTruoc.Location = new Point(562, 29);
            txtTraTruoc.MaxLength = 15;
            txtTraTruoc.Name = "txtTraTruoc";
            txtTraTruoc.Size = new Size(200, 25);
            txtTraTruoc.TabIndex = 7;
            txtTraTruoc.Text = "0";
            txtTraTruoc.TextAlign = HorizontalAlignment.Right;
            // 
            // lblHinhThuc
            // 
            lblHinhThuc.AutoSize = true;
            lblHinhThuc.Location = new Point(450, 74);
            lblHinhThuc.Name = "lblHinhThuc";
            lblHinhThuc.Size = new Size(73, 19);
            lblHinhThuc.TabIndex = 8;
            lblHinhThuc.Text = "Hình thức:";
            // 
            // cboHinhThuc
            // 
            cboHinhThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHinhThuc.FormattingEnabled = true;
            cboHinhThuc.Location = new Point(562, 71);
            cboHinhThuc.Name = "cboHinhThuc";
            cboHinhThuc.Size = new Size(200, 25);
            cboHinhThuc.TabIndex = 9;
            // 
            // btnMoi
            // 
            btnMoi.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnMoi.BackColor = Color.FromArgb(239, 246, 255);
            btnMoi.Cursor = Cursors.Hand;
            btnMoi.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnMoi.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 234, 254);
            btnMoi.FlatStyle = FlatStyle.Flat;
            btnMoi.ForeColor = Color.FromArgb(29, 78, 216);
            btnMoi.Location = new Point(1006, 548);
            btnMoi.Name = "btnMoi";
            btnMoi.Size = new Size(160, 40);
            btnMoi.TabIndex = 5;
            btnMoi.Text = "Mới";
            btnMoi.UseVisualStyleBackColor = false;
            btnMoi.Click += btnMoi_Click;
            // 
            // btnLapDon
            // 
            btnLapDon.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnLapDon.BackColor = Color.FromArgb(37, 99, 235);
            btnLapDon.Cursor = Cursors.Hand;
            btnLapDon.FlatAppearance.BorderSize = 0;
            btnLapDon.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnLapDon.FlatStyle = FlatStyle.Flat;
            btnLapDon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLapDon.ForeColor = Color.White;
            btnLapDon.Location = new Point(1006, 594);
            btnLapDon.Name = "btnLapDon";
            btnLapDon.Size = new Size(160, 40);
            btnLapDon.TabIndex = 6;
            btnLapDon.Text = "Lập đơn";
            btnLapDon.UseVisualStyleBackColor = false;
            btnLapDon.Click += btnLapDon_Click;
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnThoat.BackColor = Color.White;
            btnThoat.Cursor = Cursors.Hand;
            btnThoat.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            btnThoat.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.ForeColor = Color.FromArgb(185, 28, 28);
            btnThoat.Location = new Point(1006, 640);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(160, 40);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // frmNhanDo
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            CancelButton = btnThoat;
            ClientSize = new Size(1180, 700);
            Controls.Add(lblTieuDe);
            Controls.Add(grpDon);
            Controls.Add(grpDichVu);
            Controls.Add(grpDoGiat);
            Controls.Add(grpThanhToan);
            Controls.Add(btnMoi);
            Controls.Add(btnLapDon);
            Controls.Add(btnThoat);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(30, 41, 59);
            MinimumSize = new Size(1120, 620);
            Name = "frmNhanDo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nhận đồ giặt";
            Load += frmNhanDo_Load;
            grpDon.ResumeLayout(false);
            grpDon.PerformLayout();
            grpDichVu.ResumeLayout(false);
            grpDichVu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).EndInit();
            grpDoGiat.ResumeLayout(false);
            grpDoGiat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoGiat).EndInit();
            grpThanhToan.ResumeLayout(false);
            grpThanhToan.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpDon;
        private Label lblKhach;
        private ComboBox cboKhach;
        private Label lblHang;
        private Label lblNhanVien;
        private ComboBox cboNhanVien;
        private Label lblGhiChu;
        private TextBox txtGhiChu;
        private Label lblNgayHenTra;
        private DateTimePicker dtpNgayHenTra;
        private GroupBox grpDichVu;
        private Label lblDichVu;
        private ComboBox cboDichVu;
        private Label lblSoLuong;
        private NumericUpDown nudSoLuong;
        private Button btnThemDichVu;
        private Button btnBoDichVu;
        private DataGridView dgvDichVu;
        private GroupBox grpDoGiat;
        private Label lblMoTa;
        private TextBox txtMoTa;
        private Label lblTinhTrang;
        private TextBox txtTinhTrang;
        private Button btnThemDo;
        private Button btnBoDo;
        private DataGridView dgvDoGiat;
        private GroupBox grpThanhToan;
        private Label lblTienDichVu;
        private Label lblTienDichVuGiaTri;
        private Label lblGiamGia;
        private Label lblGiamGiaGiaTri;
        private Label lblTongTien;
        private Label lblTongTienGiaTri;
        private Label lblTraTruoc;
        private TextBox txtTraTruoc;
        private Label lblHinhThuc;
        private ComboBox cboHinhThuc;
        private Button btnMoi;
        private Button btnLapDon;
        private Button btnThoat;
        private DataGridViewTextBoxColumn colTenDichVu;
        private DataGridViewTextBoxColumn colDonVi;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colThanhTien;
        private DataGridViewTextBoxColumn colMoTa;
        private DataGridViewTextBoxColumn colTinhTrang;
    }
}
