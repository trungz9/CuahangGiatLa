namespace QuanLyGiatLa.View.Forms
{
    partial class frmKhachHang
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
            lblMaKhach = new Label();
            txtMaKhach = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblDiaChi = new Label();
            txtDiaChi = new TextBox();
            lblSoDienThoai = new Label();
            txtSoDienThoai = new TextBox();
            lblDiem = new Label();
            txtDiem = new TextBox();
            btnMoi = new Button();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            grpDanhSach = new GroupBox();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblTong = new Label();
            dgvKhachHang = new DataGridView();
            colMaKhach = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colSoDienThoai = new DataGridViewTextBoxColumn();
            colDiaChi = new DataGridViewTextBoxColumn();
            colDiem = new DataGridViewTextBoxColumn();
            grpThongTin.SuspendLayout();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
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
            lblTieuDe.Text = "QUẢN LÝ KHÁCH HÀNG";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTin
            // 
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.BackColor = Color.White;
            grpThongTin.Controls.Add(lblMaKhach);
            grpThongTin.Controls.Add(txtMaKhach);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblDiaChi);
            grpThongTin.Controls.Add(txtDiaChi);
            grpThongTin.Controls.Add(lblSoDienThoai);
            grpThongTin.Controls.Add(txtSoDienThoai);
            grpThongTin.Controls.Add(lblDiem);
            grpThongTin.Controls.Add(txtDiem);
            grpThongTin.ForeColor = Color.FromArgb(30, 41, 59);
            grpThongTin.Location = new Point(14, 62);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(786, 222);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin khách hàng";
            // 
            // lblMaKhach
            // 
            lblMaKhach.AutoSize = true;
            lblMaKhach.Location = new Point(18, 46);
            lblMaKhach.Name = "lblMaKhach";
            lblMaKhach.Size = new Size(71, 19);
            lblMaKhach.TabIndex = 0;
            lblMaKhach.Text = "Mã khách:";
            // 
            // txtMaKhach
            // 
            txtMaKhach.CharacterCasing = CharacterCasing.Upper;
            txtMaKhach.Location = new Point(122, 42);
            txtMaKhach.MaxLength = 10;
            txtMaKhach.Name = "txtMaKhach";
            txtMaKhach.Size = new Size(210, 25);
            txtMaKhach.TabIndex = 1;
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
            txtHoTen.Location = new Point(122, 92);
            txtHoTen.MaxLength = 100;
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(290, 25);
            txtHoTen.TabIndex = 3;
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Location = new Point(18, 146);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(56, 19);
            lblDiaChi.TabIndex = 4;
            lblDiaChi.Text = "Địa chỉ:";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDiaChi.Location = new Point(122, 142);
            txtDiaChi.MaxLength = 200;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(642, 25);
            txtDiaChi.TabIndex = 5;
            // 
            // lblSoDienThoai
            // 
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Location = new Point(444, 46);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(94, 19);
            lblSoDienThoai.TabIndex = 6;
            lblSoDienThoai.Text = "Số điện thoại:";
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Location = new Point(564, 42);
            txtSoDienThoai.MaxLength = 10;
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(200, 25);
            txtSoDienThoai.TabIndex = 7;
            // 
            // lblDiem
            // 
            lblDiem.AutoSize = true;
            lblDiem.Location = new Point(444, 96);
            lblDiem.Name = "lblDiem";
            lblDiem.Size = new Size(94, 19);
            lblDiem.TabIndex = 8;
            lblDiem.Text = "Điểm tích lũy:";
            // 
            // txtDiem
            // 
            txtDiem.BackColor = Color.FromArgb(241, 245, 249);
            txtDiem.Location = new Point(564, 92);
            txtDiem.Name = "txtDiem";
            txtDiem.ReadOnly = true;
            txtDiem.Size = new Size(200, 25);
            txtDiem.TabIndex = 9;
            txtDiem.TabStop = false;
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
            grpDanhSach.Controls.Add(dgvKhachHang);
            grpDanhSach.ForeColor = Color.FromArgb(30, 41, 59);
            grpDanhSach.Location = new Point(14, 296);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(952, 330);
            grpDanhSach.TabIndex = 7;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách khách hàng";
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
            txtTimKiem.PlaceholderText = "Mã, họ tên hoặc SĐT khách";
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
            // dgvKhachHang
            // 
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.AllowUserToDeleteRows = false;
            dgvKhachHang.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvKhachHang.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvKhachHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.BackgroundColor = Color.White;
            dgvKhachHang.BorderStyle = BorderStyle.FixedSingle;
            dgvKhachHang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvKhachHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvKhachHang.ColumnHeadersHeight = 34;
            dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKhachHang.Columns.AddRange(new DataGridViewColumn[] { colMaKhach, colHoTen, colSoDienThoai, colDiaChi, colDiem });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvKhachHang.DefaultCellStyle = dataGridViewCellStyle3;
            dgvKhachHang.EnableHeadersVisualStyles = false;
            dgvKhachHang.GridColor = Color.FromArgb(226, 232, 240);
            dgvKhachHang.Location = new Point(14, 64);
            dgvKhachHang.MultiSelect = false;
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.RowHeadersVisible = false;
            dgvKhachHang.RowTemplate.Height = 30;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.Size = new Size(924, 252);
            dgvKhachHang.TabIndex = 3;
            dgvKhachHang.SelectionChanged += dgvKhachHang_SelectionChanged;
            // 
            // colMaKhach
            // 
            colMaKhach.DataPropertyName = "MaKhach";
            colMaKhach.FillWeight = 55F;
            colMaKhach.HeaderText = "Mã khách";
            colMaKhach.MinimumWidth = 90;
            colMaKhach.Name = "colMaKhach";
            colMaKhach.ReadOnly = true;
            // 
            // colHoTen
            // 
            colHoTen.DataPropertyName = "HoTen";
            colHoTen.FillWeight = 115F;
            colHoTen.HeaderText = "Họ tên";
            colHoTen.MinimumWidth = 170;
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            // 
            // colSoDienThoai
            // 
            colSoDienThoai.DataPropertyName = "SoDienThoai";
            colSoDienThoai.FillWeight = 75F;
            colSoDienThoai.HeaderText = "Số điện thoại";
            colSoDienThoai.MinimumWidth = 120;
            colSoDienThoai.Name = "colSoDienThoai";
            colSoDienThoai.ReadOnly = true;
            // 
            // colDiaChi
            // 
            colDiaChi.DataPropertyName = "DiaChi";
            colDiaChi.FillWeight = 130F;
            colDiaChi.HeaderText = "Địa chỉ";
            colDiaChi.MinimumWidth = 210;
            colDiaChi.Name = "colDiaChi";
            colDiaChi.ReadOnly = true;
            // 
            // colDiem
            // 
            colDiem.DataPropertyName = "DiemTichLuy";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDiem.DefaultCellStyle = dataGridViewCellStyle4;
            colDiem.FillWeight = 45F;
            colDiem.HeaderText = "Điểm";
            colDiem.MinimumWidth = 70;
            colDiem.Name = "colDiem";
            colDiem.ReadOnly = true;
            // 
            // frmKhachHang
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
            Name = "frmKhachHang";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý khách hàng";
            Load += frmKhachHang_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            grpDanhSach.ResumeLayout(false);
            grpDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpThongTin;
        private Label lblMaKhach;
        private TextBox txtMaKhach;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblDiaChi;
        private TextBox txtDiaChi;
        private Label lblSoDienThoai;
        private TextBox txtSoDienThoai;
        private Label lblDiem;
        private TextBox txtDiem;
        private Button btnMoi;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThoat;
        private GroupBox grpDanhSach;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Label lblTong;
        private DataGridView dgvKhachHang;
        private DataGridViewTextBoxColumn colMaKhach;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colSoDienThoai;
        private DataGridViewTextBoxColumn colDiaChi;
        private DataGridViewTextBoxColumn colDiem;
    }
}
