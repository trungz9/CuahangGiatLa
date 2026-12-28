namespace QuanLyGiatLa.View.Forms
{
    partial class frmLoaiDichVu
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
            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            lblMaLoai = new Label();
            txtMaLoai = new TextBox();
            lblTenLoai = new Label();
            txtTenLoai = new TextBox();
            btnMoi = new Button();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            grpDanhSach = new GroupBox();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblTong = new Label();
            dgvLoaiDichVu = new DataGridView();
            colMaLoai = new DataGridViewTextBoxColumn();
            colTenLoai = new DataGridViewTextBoxColumn();
            grpThongTin.SuspendLayout();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiDichVu).BeginInit();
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
            lblTieuDe.Size = new Size(840, 48);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ LOẠI DỊCH VỤ";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTin
            // 
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.BackColor = Color.White;
            grpThongTin.Controls.Add(lblMaLoai);
            grpThongTin.Controls.Add(txtMaLoai);
            grpThongTin.Controls.Add(lblTenLoai);
            grpThongTin.Controls.Add(txtTenLoai);
            grpThongTin.ForeColor = Color.FromArgb(30, 41, 59);
            grpThongTin.Location = new Point(14, 62);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(646, 222);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin loại dịch vụ";
            // 
            // lblMaLoai
            // 
            lblMaLoai.AutoSize = true;
            lblMaLoai.Location = new Point(20, 48);
            lblMaLoai.Name = "lblMaLoai";
            lblMaLoai.Size = new Size(59, 19);
            lblMaLoai.TabIndex = 0;
            lblMaLoai.Text = "Mã loại:";
            // 
            // txtMaLoai
            // 
            txtMaLoai.CharacterCasing = CharacterCasing.Upper;
            txtMaLoai.Location = new Point(120, 44);
            txtMaLoai.MaxLength = 10;
            txtMaLoai.Name = "txtMaLoai";
            txtMaLoai.Size = new Size(210, 25);
            txtMaLoai.TabIndex = 1;
            // 
            // lblTenLoai
            // 
            lblTenLoai.AutoSize = true;
            lblTenLoai.Location = new Point(20, 96);
            lblTenLoai.Name = "lblTenLoai";
            lblTenLoai.Size = new Size(61, 19);
            lblTenLoai.TabIndex = 2;
            lblTenLoai.Text = "Tên loại:";
            // 
            // txtTenLoai
            // 
            txtTenLoai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTenLoai.Location = new Point(120, 92);
            txtTenLoai.MaxLength = 100;
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.Size = new Size(494, 25);
            txtTenLoai.TabIndex = 3;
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
            btnMoi.Location = new Point(676, 68);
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
            btnThem.Location = new Point(676, 112);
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
            btnSua.Location = new Point(676, 156);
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
            btnXoa.Location = new Point(676, 200);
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
            btnThoat.Location = new Point(676, 244);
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
            grpDanhSach.Controls.Add(dgvLoaiDichVu);
            grpDanhSach.ForeColor = Color.FromArgb(30, 41, 59);
            grpDanhSach.Location = new Point(14, 296);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(812, 290);
            grpDanhSach.TabIndex = 7;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách loại dịch vụ";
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
            txtTimKiem.PlaceholderText = "Mã hoặc tên loại dịch vụ";
            txtTimKiem.Size = new Size(290, 25);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // lblTong
            // 
            lblTong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTong.ForeColor = Color.FromArgb(30, 64, 175);
            lblTong.Location = new Point(638, 30);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(160, 24);
            lblTong.TabIndex = 2;
            lblTong.Text = "Tổng: 0";
            lblTong.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvLoaiDichVu
            // 
            dgvLoaiDichVu.AllowUserToAddRows = false;
            dgvLoaiDichVu.AllowUserToDeleteRows = false;
            dgvLoaiDichVu.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvLoaiDichVu.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvLoaiDichVu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLoaiDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaiDichVu.BackgroundColor = Color.White;
            dgvLoaiDichVu.BorderStyle = BorderStyle.FixedSingle;
            dgvLoaiDichVu.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvLoaiDichVu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvLoaiDichVu.ColumnHeadersHeight = 34;
            dgvLoaiDichVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLoaiDichVu.Columns.AddRange(new DataGridViewColumn[] { colMaLoai, colTenLoai });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvLoaiDichVu.DefaultCellStyle = dataGridViewCellStyle3;
            dgvLoaiDichVu.EnableHeadersVisualStyles = false;
            dgvLoaiDichVu.GridColor = Color.FromArgb(226, 232, 240);
            dgvLoaiDichVu.Location = new Point(14, 64);
            dgvLoaiDichVu.MultiSelect = false;
            dgvLoaiDichVu.Name = "dgvLoaiDichVu";
            dgvLoaiDichVu.ReadOnly = true;
            dgvLoaiDichVu.RowHeadersVisible = false;
            dgvLoaiDichVu.RowTemplate.Height = 30;
            dgvLoaiDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoaiDichVu.Size = new Size(784, 212);
            dgvLoaiDichVu.TabIndex = 3;
            dgvLoaiDichVu.SelectionChanged += dgvLoaiDichVu_SelectionChanged;
            // 
            // colMaLoai
            // 
            colMaLoai.DataPropertyName = "MaLoai";
            colMaLoai.FillWeight = 30F;
            colMaLoai.HeaderText = "Mã loại";
            colMaLoai.MinimumWidth = 120;
            colMaLoai.Name = "colMaLoai";
            colMaLoai.ReadOnly = true;
            // 
            // colTenLoai
            // 
            colTenLoai.DataPropertyName = "TenLoai";
            colTenLoai.FillWeight = 100F;
            colTenLoai.HeaderText = "Tên loại";
            colTenLoai.MinimumWidth = 250;
            colTenLoai.Name = "colTenLoai";
            colTenLoai.ReadOnly = true;
            // 
            // frmLoaiDichVu
            // 
            AcceptButton = btnThem;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            CancelButton = btnThoat;
            ClientSize = new Size(840, 600);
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
            MinimumSize = new Size(840, 560);
            Name = "frmLoaiDichVu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý loại dịch vụ";
            Load += frmLoaiDichVu_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            grpDanhSach.ResumeLayout(false);
            grpDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiDichVu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpThongTin;
        private Label lblMaLoai;
        private TextBox txtMaLoai;
        private Label lblTenLoai;
        private TextBox txtTenLoai;
        private Button btnMoi;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThoat;
        private GroupBox grpDanhSach;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Label lblTong;
        private DataGridView dgvLoaiDichVu;
        private DataGridViewTextBoxColumn colMaLoai;
        private DataGridViewTextBoxColumn colTenLoai;
    }
}
