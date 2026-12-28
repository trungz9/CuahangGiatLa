namespace QuanLyGiatLa.View.Forms
{
    partial class frmNhanVien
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
            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            lblMaNhanVien = new Label();
            txtMaNhanVien = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblSoDienThoai = new Label();
            txtSoDienThoai = new TextBox();
            lblNgayVaoLam = new Label();
            dtpNgayVaoLam = new DateTimePicker();
            chkDangLam = new CheckBox();
            btnMoi = new Button();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            grpDanhSach = new GroupBox();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblTong = new Label();
            dgvNhanVien = new DataGridView();
            colMaNhanVien = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colSoDienThoai = new DataGridViewTextBoxColumn();
            colNgayVaoLam = new DataGridViewTextBoxColumn();
            colDangLam = new DataGridViewCheckBoxColumn();
            grpThongTin.SuspendLayout();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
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
            lblTieuDe.Text = "QUẢN LÝ NHÂN VIÊN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTin
            // 
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.BackColor = Color.White;
            grpThongTin.Controls.Add(lblMaNhanVien);
            grpThongTin.Controls.Add(txtMaNhanVien);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblSoDienThoai);
            grpThongTin.Controls.Add(txtSoDienThoai);
            grpThongTin.Controls.Add(lblNgayVaoLam);
            grpThongTin.Controls.Add(dtpNgayVaoLam);
            grpThongTin.Controls.Add(chkDangLam);
            grpThongTin.ForeColor = Color.FromArgb(30, 41, 59);
            grpThongTin.Location = new Point(14, 62);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(786, 222);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin nhân viên";
            // 
            // lblMaNhanVien
            // 
            lblMaNhanVien.AutoSize = true;
            lblMaNhanVien.Location = new Point(18, 46);
            lblMaNhanVien.Name = "lblMaNhanVien";
            lblMaNhanVien.Size = new Size(99, 19);
            lblMaNhanVien.TabIndex = 0;
            lblMaNhanVien.Text = "Mã nhân viên:";
            // 
            // txtMaNhanVien
            // 
            txtMaNhanVien.CharacterCasing = CharacterCasing.Upper;
            txtMaNhanVien.Location = new Point(132, 42);
            txtMaNhanVien.MaxLength = 10;
            txtMaNhanVien.Name = "txtMaNhanVien";
            txtMaNhanVien.Size = new Size(210, 25);
            txtMaNhanVien.TabIndex = 1;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(18, 96);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(56, 19);
            lblHoTen.TabIndex = 2;
            lblHoTen.Text = "Họ tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(132, 92);
            txtHoTen.MaxLength = 100;
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(280, 25);
            txtHoTen.TabIndex = 3;
            // 
            // lblSoDienThoai
            // 
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Location = new Point(444, 46);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(94, 19);
            lblSoDienThoai.TabIndex = 4;
            lblSoDienThoai.Text = "Số điện thoại:";
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Location = new Point(564, 42);
            txtSoDienThoai.MaxLength = 10;
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(200, 25);
            txtSoDienThoai.TabIndex = 5;
            // 
            // lblNgayVaoLam
            // 
            lblNgayVaoLam.AutoSize = true;
            lblNgayVaoLam.Location = new Point(444, 96);
            lblNgayVaoLam.Name = "lblNgayVaoLam";
            lblNgayVaoLam.Size = new Size(97, 19);
            lblNgayVaoLam.TabIndex = 6;
            lblNgayVaoLam.Text = "Ngày vào làm:";
            // 
            // dtpNgayVaoLam
            // 
            dtpNgayVaoLam.CustomFormat = "dd/MM/yyyy";
            dtpNgayVaoLam.Format = DateTimePickerFormat.Custom;
            dtpNgayVaoLam.Location = new Point(564, 92);
            dtpNgayVaoLam.Name = "dtpNgayVaoLam";
            dtpNgayVaoLam.Size = new Size(200, 25);
            dtpNgayVaoLam.TabIndex = 7;
            // 
            // chkDangLam
            // 
            chkDangLam.Checked = true;
            chkDangLam.CheckState = CheckState.Checked;
            chkDangLam.Location = new Point(132, 144);
            chkDangLam.Name = "chkDangLam";
            chkDangLam.Size = new Size(130, 24);
            chkDangLam.TabIndex = 8;
            chkDangLam.Text = "Đang làm";
            chkDangLam.UseVisualStyleBackColor = true;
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
            btnMoi.Size = new Size(150, 38);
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
            btnThem.Location = new Point(816, 112);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(150, 38);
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
            btnSua.Location = new Point(816, 156);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(150, 38);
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
            btnXoa.Location = new Point(816, 200);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(150, 38);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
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
            btnThoat.Location = new Point(816, 244);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(150, 38);
            btnThoat.TabIndex = 6;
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
            grpDanhSach.Controls.Add(lblTong);
            grpDanhSach.Controls.Add(dgvNhanVien);
            grpDanhSach.ForeColor = Color.FromArgb(30, 41, 59);
            grpDanhSach.Location = new Point(14, 296);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(952, 330);
            grpDanhSach.TabIndex = 7;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách nhân viên";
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
            txtTimKiem.PlaceholderText = "Mã, họ tên hoặc SĐT nhân viên";
            txtTimKiem.Size = new Size(290, 25);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // lblTong
            // 
            lblTong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTong.ForeColor = Color.FromArgb(30, 64, 175);
            lblTong.Location = new Point(778, 30);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(160, 24);
            lblTong.TabIndex = 2;
            lblTong.Text = "Tổng: 0";
            lblTong.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.AllowUserToDeleteRows = false;
            dgvNhanVien.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvNhanVien.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvNhanVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.BackgroundColor = Color.White;
            dgvNhanVien.BorderStyle = BorderStyle.FixedSingle;
            dgvNhanVien.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvNhanVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvNhanVien.ColumnHeadersHeight = 34;
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvNhanVien.Columns.AddRange(new DataGridViewColumn[] { colMaNhanVien, colHoTen, colSoDienThoai, colNgayVaoLam, colDangLam });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvNhanVien.DefaultCellStyle = dataGridViewCellStyle3;
            dgvNhanVien.EnableHeadersVisualStyles = false;
            dgvNhanVien.GridColor = Color.FromArgb(226, 232, 240);
            dgvNhanVien.Location = new Point(14, 64);
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.RowHeadersVisible = false;
            dgvNhanVien.RowTemplate.Height = 30;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.Size = new Size(924, 252);
            dgvNhanVien.TabIndex = 3;
            dgvNhanVien.SelectionChanged += dgvNhanVien_SelectionChanged;
            // 
            // colMaNhanVien
            // 
            colMaNhanVien.DataPropertyName = "MaNhanVien";
            colMaNhanVien.FillWeight = 65F;
            colMaNhanVien.HeaderText = "Mã nhân viên";
            colMaNhanVien.MinimumWidth = 115;
            colMaNhanVien.Name = "colMaNhanVien";
            colMaNhanVien.ReadOnly = true;
            // 
            // colHoTen
            // 
            colHoTen.DataPropertyName = "HoTen";
            colHoTen.FillWeight = 125F;
            colHoTen.HeaderText = "Họ tên";
            colHoTen.MinimumWidth = 180;
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            // 
            // colSoDienThoai
            // 
            colSoDienThoai.DataPropertyName = "SoDienThoai";
            colSoDienThoai.FillWeight = 80F;
            colSoDienThoai.HeaderText = "Số điện thoại";
            colSoDienThoai.MinimumWidth = 120;
            colSoDienThoai.Name = "colSoDienThoai";
            colSoDienThoai.ReadOnly = true;
            // 
            // colNgayVaoLam
            // 
            colNgayVaoLam.DataPropertyName = "NgayVaoLam";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "dd/MM/yyyy";
            colNgayVaoLam.DefaultCellStyle = dataGridViewCellStyle4;
            colNgayVaoLam.FillWeight = 75F;
            colNgayVaoLam.HeaderText = "Ngày vào làm";
            colNgayVaoLam.MinimumWidth = 115;
            colNgayVaoLam.Name = "colNgayVaoLam";
            colNgayVaoLam.ReadOnly = true;
            // 
            // colDangLam
            // 
            colDangLam.DataPropertyName = "DangLam";
            colDangLam.FillWeight = 50F;
            colDangLam.HeaderText = "Đang làm";
            colDangLam.MinimumWidth = 85;
            colDangLam.Name = "colDangLam";
            colDangLam.ReadOnly = true;
            // 
            // frmNhanVien
            // 
            AcceptButton = btnThem;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            CancelButton = btnThoat;
            ClientSize = new Size(980, 640);
            Controls.Add(lblTieuDe);
            Controls.Add(grpThongTin);
            Controls.Add(btnMoi);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnThoat);
            Controls.Add(grpDanhSach);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(30, 41, 59);
            MinimumSize = new Size(980, 560);
            Name = "frmNhanVien";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý nhân viên";
            Load += frmNhanVien_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            grpDanhSach.ResumeLayout(false);
            grpDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpThongTin;
        private Label lblMaNhanVien;
        private TextBox txtMaNhanVien;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblSoDienThoai;
        private TextBox txtSoDienThoai;
        private Label lblNgayVaoLam;
        private DateTimePicker dtpNgayVaoLam;
        private CheckBox chkDangLam;
        private Button btnMoi;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThoat;
        private GroupBox grpDanhSach;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Label lblTong;
        private DataGridView dgvNhanVien;
        private DataGridViewTextBoxColumn colMaNhanVien;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colSoDienThoai;
        private DataGridViewTextBoxColumn colNgayVaoLam;
        private DataGridViewCheckBoxColumn colDangLam;
    }
}
