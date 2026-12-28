namespace QuanLyGiatLa.View.Forms
{
    partial class frmTraDo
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
            lblTieuDe = new Label();
            grpDanhSach = new GroupBox();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblTong = new Label();
            dgvDonGiat = new DataGridView();
            colMaDon = new DataGridViewTextBoxColumn();
            colKhach = new DataGridViewTextBoxColumn();
            colNgayNhan = new DataGridViewTextBoxColumn();
            colNgayHenTra = new DataGridViewTextBoxColumn();
            colTongTien = new DataGridViewTextBoxColumn();
            colDaThu = new DataGridViewTextBoxColumn();
            colConLai = new DataGridViewTextBoxColumn();
            grpDoGiat = new GroupBox();
            dgvDoGiat = new DataGridView();
            colMaDo = new DataGridViewTextBoxColumn();
            colMoTa = new DataGridViewTextBoxColumn();
            colTinhTrang = new DataGridViewTextBoxColumn();
            grpThanhToan = new GroupBox();
            lblDon = new Label();
            lblDonGiaTri = new Label();
            lblTongTien = new Label();
            lblTongTienGiaTri = new Label();
            lblDaThu = new Label();
            lblDaThuGiaTri = new Label();
            lblConLai = new Label();
            lblConLaiGiaTri = new Label();
            lblHinhThuc = new Label();
            cboHinhThuc = new ComboBox();
            btnTraDo = new Button();
            btnThoat = new Button();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonGiat).BeginInit();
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
            lblTieuDe.Size = new Size(1100, 48);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "TRẢ ĐỒ VÀ THU TIỀN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpDanhSach.BackColor = Color.White;
            grpDanhSach.Controls.Add(lblTimKiem);
            grpDanhSach.Controls.Add(txtTimKiem);
            grpDanhSach.Controls.Add(lblTong);
            grpDanhSach.Controls.Add(dgvDonGiat);
            grpDanhSach.ForeColor = Color.FromArgb(30, 41, 59);
            grpDanhSach.Location = new Point(14, 60);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(1072, 284);
            grpDanhSach.TabIndex = 1;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Đơn sẵn sàng trả";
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
            txtTimKiem.Size = new Size(310, 25);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // lblTong
            // 
            lblTong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTong.ForeColor = Color.FromArgb(30, 64, 175);
            lblTong.Location = new Point(898, 30);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(160, 24);
            lblTong.TabIndex = 2;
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
            dgvDonGiat.Columns.AddRange(new DataGridViewColumn[] { colMaDon, colKhach, colNgayNhan, colNgayHenTra, colTongTien, colDaThu, colConLai });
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
            dgvDonGiat.Size = new Size(1044, 206);
            dgvDonGiat.TabIndex = 3;
            dgvDonGiat.SelectionChanged += dgvDonGiat_SelectionChanged;
            // 
            // colMaDon
            // 
            colMaDon.DataPropertyName = "MaDon";
            colMaDon.FillWeight = 85F;
            colMaDon.HeaderText = "Mã đơn";
            colMaDon.MinimumWidth = 120;
            colMaDon.Name = "colMaDon";
            colMaDon.ReadOnly = true;
            // 
            // colKhach
            // 
            colKhach.DataPropertyName = "KhachHang";
            colKhach.FillWeight = 120F;
            colKhach.HeaderText = "Khách hàng";
            colKhach.MinimumWidth = 160;
            colKhach.Name = "colKhach";
            colKhach.ReadOnly = true;
            // 
            // colNgayNhan
            // 
            colNgayNhan.DataPropertyName = "NgayNhan";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "dd/MM/yyyy HH:mm";
            colNgayNhan.DefaultCellStyle = dataGridViewCellStyle4;
            colNgayNhan.FillWeight = 95F;
            colNgayNhan.HeaderText = "Ngày nhận";
            colNgayNhan.MinimumWidth = 130;
            colNgayNhan.Name = "colNgayNhan";
            colNgayNhan.ReadOnly = true;
            // 
            // colNgayHenTra
            // 
            colNgayHenTra.DataPropertyName = "NgayHenTra";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Format = "dd/MM/yyyy HH:mm";
            colNgayHenTra.DefaultCellStyle = dataGridViewCellStyle5;
            colNgayHenTra.FillWeight = 95F;
            colNgayHenTra.HeaderText = "Hẹn trả";
            colNgayHenTra.MinimumWidth = 130;
            colNgayHenTra.Name = "colNgayHenTra";
            colNgayHenTra.ReadOnly = true;
            // 
            // colTongTien
            // 
            colTongTien.DataPropertyName = "TongTien";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N0";
            colTongTien.DefaultCellStyle = dataGridViewCellStyle6;
            colTongTien.FillWeight = 70F;
            colTongTien.HeaderText = "Tổng tiền";
            colTongTien.MinimumWidth = 95;
            colTongTien.Name = "colTongTien";
            colTongTien.ReadOnly = true;
            // 
            // colDaThu
            // 
            colDaThu.DataPropertyName = "DaThu";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "N0";
            colDaThu.DefaultCellStyle = dataGridViewCellStyle7;
            colDaThu.FillWeight = 65F;
            colDaThu.HeaderText = "Đã thu";
            colDaThu.MinimumWidth = 88;
            colDaThu.Name = "colDaThu";
            colDaThu.ReadOnly = true;
            // 
            // colConLai
            // 
            colConLai.DataPropertyName = "ConLai";
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle8.Format = "N0";
            colConLai.DefaultCellStyle = dataGridViewCellStyle8;
            colConLai.FillWeight = 65F;
            colConLai.HeaderText = "Còn lại";
            colConLai.MinimumWidth = 88;
            colConLai.Name = "colConLai";
            colConLai.ReadOnly = true;
            // 
            // grpDoGiat
            // 
            grpDoGiat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpDoGiat.BackColor = Color.White;
            grpDoGiat.Controls.Add(dgvDoGiat);
            grpDoGiat.ForeColor = Color.FromArgb(30, 41, 59);
            grpDoGiat.Location = new Point(14, 354);
            grpDoGiat.Name = "grpDoGiat";
            grpDoGiat.Size = new Size(600, 312);
            grpDoGiat.TabIndex = 2;
            grpDoGiat.TabStop = false;
            grpDoGiat.Text = "Món đồ cần giao (đối chiếu mã thẻ)";
            // 
            // dgvDoGiat
            // 
            dgvDoGiat.AllowUserToAddRows = false;
            dgvDoGiat.AllowUserToDeleteRows = false;
            dgvDoGiat.AllowUserToResizeRows = false;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(248, 250, 252);
            dgvDoGiat.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            dgvDoGiat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDoGiat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoGiat.BackgroundColor = Color.White;
            dgvDoGiat.BorderStyle = BorderStyle.FixedSingle;
            dgvDoGiat.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle10.ForeColor = Color.White;
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle10.SelectionForeColor = Color.White;
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            dgvDoGiat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            dgvDoGiat.ColumnHeadersHeight = 34;
            dgvDoGiat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDoGiat.Columns.AddRange(new DataGridViewColumn[] { colMaDo, colMoTa, colTinhTrang });
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = Color.White;
            dataGridViewCellStyle11.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle11.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle11.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle11.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.False;
            dgvDoGiat.DefaultCellStyle = dataGridViewCellStyle11;
            dgvDoGiat.EnableHeadersVisualStyles = false;
            dgvDoGiat.GridColor = Color.FromArgb(226, 232, 240);
            dgvDoGiat.Location = new Point(14, 28);
            dgvDoGiat.MultiSelect = false;
            dgvDoGiat.Name = "dgvDoGiat";
            dgvDoGiat.ReadOnly = true;
            dgvDoGiat.RowHeadersVisible = false;
            dgvDoGiat.RowTemplate.Height = 30;
            dgvDoGiat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoGiat.Size = new Size(572, 270);
            dgvDoGiat.TabIndex = 0;
            // 
            // colMaDo
            // 
            colMaDo.DataPropertyName = "MaDo";
            colMaDo.FillWeight = 95F;
            colMaDo.HeaderText = "Mã đồ";
            colMaDo.MinimumWidth = 142;
            colMaDo.Name = "colMaDo";
            colMaDo.ReadOnly = true;
            // 
            // colMoTa
            // 
            colMoTa.DataPropertyName = "MoTa";
            colMoTa.FillWeight = 120F;
            colMoTa.HeaderText = "Mô tả";
            colMoTa.MinimumWidth = 175;
            colMoTa.Name = "colMoTa";
            colMoTa.ReadOnly = true;
            // 
            // colTinhTrang
            // 
            colTinhTrang.DataPropertyName = "TinhTrang";
            colTinhTrang.FillWeight = 95F;
            colTinhTrang.HeaderText = "Tình trạng lúc nhận";
            colTinhTrang.MinimumWidth = 145;
            colTinhTrang.Name = "colTinhTrang";
            colTinhTrang.ReadOnly = true;
            // 
            // grpThanhToan
            // 
            grpThanhToan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpThanhToan.BackColor = Color.White;
            grpThanhToan.Controls.Add(lblDon);
            grpThanhToan.Controls.Add(lblDonGiaTri);
            grpThanhToan.Controls.Add(lblTongTien);
            grpThanhToan.Controls.Add(lblTongTienGiaTri);
            grpThanhToan.Controls.Add(lblDaThu);
            grpThanhToan.Controls.Add(lblDaThuGiaTri);
            grpThanhToan.Controls.Add(lblConLai);
            grpThanhToan.Controls.Add(lblConLaiGiaTri);
            grpThanhToan.Controls.Add(lblHinhThuc);
            grpThanhToan.Controls.Add(cboHinhThuc);
            grpThanhToan.ForeColor = Color.FromArgb(30, 41, 59);
            grpThanhToan.Location = new Point(626, 354);
            grpThanhToan.Name = "grpThanhToan";
            grpThanhToan.Size = new Size(460, 224);
            grpThanhToan.TabIndex = 3;
            grpThanhToan.TabStop = false;
            grpThanhToan.Text = "Thanh toán";
            // 
            // lblDon
            // 
            lblDon.AutoSize = true;
            lblDon.Location = new Point(18, 34);
            lblDon.Name = "lblDon";
            lblDon.Size = new Size(37, 19);
            lblDon.TabIndex = 0;
            lblDon.Text = "Đơn:";
            // 
            // lblDonGiaTri
            // 
            lblDonGiaTri.AutoSize = true;
            lblDonGiaTri.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDonGiaTri.ForeColor = Color.FromArgb(30, 58, 138);
            lblDonGiaTri.Location = new Point(160, 34);
            lblDonGiaTri.Name = "lblDonGiaTri";
            lblDonGiaTri.Size = new Size(15, 19);
            lblDonGiaTri.TabIndex = 1;
            lblDonGiaTri.Text = "-";
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Location = new Point(18, 68);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(71, 19);
            lblTongTien.TabIndex = 2;
            lblTongTien.Text = "Tổng tiền:";
            // 
            // lblTongTienGiaTri
            // 
            lblTongTienGiaTri.AutoSize = true;
            lblTongTienGiaTri.Location = new Point(160, 68);
            lblTongTienGiaTri.Name = "lblTongTienGiaTri";
            lblTongTienGiaTri.Size = new Size(14, 19);
            lblTongTienGiaTri.TabIndex = 3;
            lblTongTienGiaTri.Text = "-";
            // 
            // lblDaThu
            // 
            lblDaThu.AutoSize = true;
            lblDaThu.Location = new Point(18, 102);
            lblDaThu.Name = "lblDaThu";
            lblDaThu.Size = new Size(88, 19);
            lblDaThu.TabIndex = 4;
            lblDaThu.Text = "Đã trả trước:";
            // 
            // lblDaThuGiaTri
            // 
            lblDaThuGiaTri.AutoSize = true;
            lblDaThuGiaTri.Location = new Point(160, 102);
            lblDaThuGiaTri.Name = "lblDaThuGiaTri";
            lblDaThuGiaTri.Size = new Size(14, 19);
            lblDaThuGiaTri.TabIndex = 5;
            lblDaThuGiaTri.Text = "-";
            // 
            // lblConLai
            // 
            lblConLai.AutoSize = true;
            lblConLai.Location = new Point(18, 140);
            lblConLai.Name = "lblConLai";
            lblConLai.Size = new Size(92, 19);
            lblConLai.TabIndex = 6;
            lblConLai.Text = "Còn phải thu:";
            // 
            // lblConLaiGiaTri
            // 
            lblConLaiGiaTri.AutoSize = true;
            lblConLaiGiaTri.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblConLaiGiaTri.ForeColor = Color.FromArgb(220, 38, 38);
            lblConLaiGiaTri.Location = new Point(160, 136);
            lblConLaiGiaTri.Name = "lblConLaiGiaTri";
            lblConLaiGiaTri.Size = new Size(17, 23);
            lblConLaiGiaTri.TabIndex = 7;
            lblConLaiGiaTri.Text = "-";
            // 
            // lblHinhThuc
            // 
            lblHinhThuc.AutoSize = true;
            lblHinhThuc.Location = new Point(18, 182);
            lblHinhThuc.Name = "lblHinhThuc";
            lblHinhThuc.Size = new Size(73, 19);
            lblHinhThuc.TabIndex = 8;
            lblHinhThuc.Text = "Hình thức:";
            // 
            // cboHinhThuc
            // 
            cboHinhThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHinhThuc.FormattingEnabled = true;
            cboHinhThuc.Location = new Point(160, 179);
            cboHinhThuc.Name = "cboHinhThuc";
            cboHinhThuc.Size = new Size(216, 25);
            cboHinhThuc.TabIndex = 9;
            // 
            // btnTraDo
            // 
            btnTraDo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTraDo.BackColor = Color.FromArgb(37, 99, 235);
            btnTraDo.Cursor = Cursors.Hand;
            btnTraDo.FlatAppearance.BorderSize = 0;
            btnTraDo.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnTraDo.FlatStyle = FlatStyle.Flat;
            btnTraDo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTraDo.ForeColor = Color.White;
            btnTraDo.Location = new Point(626, 590);
            btnTraDo.Name = "btnTraDo";
            btnTraDo.Size = new Size(284, 44);
            btnTraDo.TabIndex = 4;
            btnTraDo.Text = "Thu tiền và trả đồ";
            btnTraDo.UseVisualStyleBackColor = false;
            btnTraDo.Click += btnTraDo_Click;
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
            btnThoat.Location = new Point(926, 590);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(160, 44);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // frmTraDo
            // 
            AcceptButton = btnTraDo;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            CancelButton = btnThoat;
            ClientSize = new Size(1100, 680);
            Controls.Add(lblTieuDe);
            Controls.Add(grpDanhSach);
            Controls.Add(grpDoGiat);
            Controls.Add(grpThanhToan);
            Controls.Add(btnTraDo);
            Controls.Add(btnThoat);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(30, 41, 59);
            MinimumSize = new Size(1040, 580);
            Name = "frmTraDo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Trả đồ và thu tiền";
            Load += frmTraDo_Load;
            grpDanhSach.ResumeLayout(false);
            grpDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonGiat).EndInit();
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
        private GroupBox grpDanhSach;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Label lblTong;
        private DataGridView dgvDonGiat;
        private GroupBox grpDoGiat;
        private DataGridView dgvDoGiat;
        private GroupBox grpThanhToan;
        private Label lblDon;
        private Label lblDonGiaTri;
        private Label lblTongTien;
        private Label lblTongTienGiaTri;
        private Label lblDaThu;
        private Label lblDaThuGiaTri;
        private Label lblConLai;
        private Label lblConLaiGiaTri;
        private Label lblHinhThuc;
        private ComboBox cboHinhThuc;
        private Button btnTraDo;
        private Button btnThoat;
        private DataGridViewTextBoxColumn colMaDon;
        private DataGridViewTextBoxColumn colKhach;
        private DataGridViewTextBoxColumn colNgayNhan;
        private DataGridViewTextBoxColumn colNgayHenTra;
        private DataGridViewTextBoxColumn colTongTien;
        private DataGridViewTextBoxColumn colDaThu;
        private DataGridViewTextBoxColumn colConLai;
        private DataGridViewTextBoxColumn colMaDo;
        private DataGridViewTextBoxColumn colMoTa;
        private DataGridViewTextBoxColumn colTinhTrang;
    }
}
