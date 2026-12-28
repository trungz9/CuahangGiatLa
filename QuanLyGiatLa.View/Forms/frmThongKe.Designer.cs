namespace QuanLyGiatLa.View.Forms
{
    partial class frmThongKe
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
            lblTieuDe = new Label();
            lblTuNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpDenNgay = new DateTimePicker();
            btnXem = new Button();
            btnThoat = new Button();
            grpTheoNgay = new GroupBox();
            dgvTheoNgay = new DataGridView();
            colNgay = new DataGridViewTextBoxColumn();
            colThu = new DataGridViewTextBoxColumn();
            colHoan = new DataGridViewTextBoxColumn();
            colThucThu = new DataGridViewTextBoxColumn();
            grpTheoDichVu = new GroupBox();
            dgvTheoDichVu = new DataGridView();
            colTenLoai = new DataGridViewTextBoxColumn();
            colTenDichVu = new DataGridViewTextBoxColumn();
            colSoDon = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            lblTong = new Label();
            grpTheoNgay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTheoNgay).BeginInit();
            grpTheoDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTheoDichVu).BeginInit();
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
            lblTieuDe.Size = new Size(1160, 48);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "THỐNG KÊ DOANH THU";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.Location = new Point(16, 68);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(63, 19);
            lblTuNgay.TabIndex = 1;
            lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(86, 65);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(145, 25);
            dtpTuNgay.TabIndex = 2;
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.Location = new Point(252, 68);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(71, 19);
            lblDenNgay.TabIndex = 3;
            lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(332, 65);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(145, 25);
            dtpDenNgay.TabIndex = 4;
            // 
            // btnXem
            // 
            btnXem.BackColor = Color.FromArgb(37, 99, 235);
            btnXem.Cursor = Cursors.Hand;
            btnXem.FlatAppearance.BorderSize = 0;
            btnXem.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnXem.FlatStyle = FlatStyle.Flat;
            btnXem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnXem.ForeColor = Color.White;
            btnXem.Location = new Point(498, 60);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(116, 36);
            btnXem.TabIndex = 5;
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = false;
            btnXem.Click += btnXem_Click;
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
            btnThoat.Location = new Point(1026, 60);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(120, 36);
            btnThoat.TabIndex = 6;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // grpTheoNgay
            // 
            grpTheoNgay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpTheoNgay.BackColor = Color.White;
            grpTheoNgay.Controls.Add(dgvTheoNgay);
            grpTheoNgay.ForeColor = Color.FromArgb(30, 41, 59);
            grpTheoNgay.Location = new Point(14, 108);
            grpTheoNgay.Name = "grpTheoNgay";
            grpTheoNgay.Size = new Size(442, 484);
            grpTheoNgay.TabIndex = 7;
            grpTheoNgay.TabStop = false;
            grpTheoNgay.Text = "Tiền thu theo ngày (theo phiếu thu)";
            // 
            // dgvTheoNgay
            // 
            dgvTheoNgay.AllowUserToAddRows = false;
            dgvTheoNgay.AllowUserToDeleteRows = false;
            dgvTheoNgay.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvTheoNgay.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvTheoNgay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTheoNgay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheoNgay.BackgroundColor = Color.White;
            dgvTheoNgay.BorderStyle = BorderStyle.FixedSingle;
            dgvTheoNgay.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvTheoNgay.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvTheoNgay.ColumnHeadersHeight = 34;
            dgvTheoNgay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTheoNgay.Columns.AddRange(new DataGridViewColumn[] { colNgay, colThu, colHoan, colThucThu });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvTheoNgay.DefaultCellStyle = dataGridViewCellStyle3;
            dgvTheoNgay.EnableHeadersVisualStyles = false;
            dgvTheoNgay.GridColor = Color.FromArgb(226, 232, 240);
            dgvTheoNgay.Location = new Point(14, 28);
            dgvTheoNgay.MultiSelect = false;
            dgvTheoNgay.Name = "dgvTheoNgay";
            dgvTheoNgay.ReadOnly = true;
            dgvTheoNgay.RowHeadersVisible = false;
            dgvTheoNgay.RowTemplate.Height = 30;
            dgvTheoNgay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTheoNgay.Size = new Size(414, 442);
            dgvTheoNgay.TabIndex = 0;
            // 
            // colNgay
            // 
            colNgay.DataPropertyName = "Ngay";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "dd/MM/yyyy";
            colNgay.DefaultCellStyle = dataGridViewCellStyle4;
            colNgay.FillWeight = 75F;
            colNgay.HeaderText = "Ngày";
            colNgay.MinimumWidth = 95;
            colNgay.Name = "colNgay";
            colNgay.ReadOnly = true;
            // 
            // colThu
            // 
            colThu.DataPropertyName = "Thu";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N0";
            colThu.DefaultCellStyle = dataGridViewCellStyle5;
            colThu.FillWeight = 75F;
            colThu.HeaderText = "Thu";
            colThu.MinimumWidth = 95;
            colThu.Name = "colThu";
            colThu.ReadOnly = true;
            // 
            // colHoan
            // 
            colHoan.DataPropertyName = "Hoan";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N0";
            colHoan.DefaultCellStyle = dataGridViewCellStyle6;
            colHoan.FillWeight = 62F;
            colHoan.HeaderText = "Hoàn";
            colHoan.MinimumWidth = 78;
            colHoan.Name = "colHoan";
            colHoan.ReadOnly = true;
            // 
            // colThucThu
            // 
            colThucThu.DataPropertyName = "ThucThu";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "N0";
            colThucThu.DefaultCellStyle = dataGridViewCellStyle7;
            colThucThu.FillWeight = 78F;
            colThucThu.HeaderText = "Thực thu";
            colThucThu.MinimumWidth = 100;
            colThucThu.Name = "colThucThu";
            colThucThu.ReadOnly = true;
            // 
            // grpTheoDichVu
            // 
            grpTheoDichVu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpTheoDichVu.BackColor = Color.White;
            grpTheoDichVu.Controls.Add(dgvTheoDichVu);
            grpTheoDichVu.ForeColor = Color.FromArgb(30, 41, 59);
            grpTheoDichVu.Location = new Point(468, 108);
            grpTheoDichVu.Name = "grpTheoDichVu";
            grpTheoDichVu.Size = new Size(678, 484);
            grpTheoDichVu.TabIndex = 8;
            grpTheoDichVu.TabStop = false;
            grpTheoDichVu.Text = "Giá trị theo dịch vụ (theo ngày nhận, trước giảm giá)";
            // 
            // dgvTheoDichVu
            // 
            dgvTheoDichVu.AllowUserToAddRows = false;
            dgvTheoDichVu.AllowUserToDeleteRows = false;
            dgvTheoDichVu.AllowUserToResizeRows = false;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(248, 250, 252);
            dgvTheoDichVu.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
            dgvTheoDichVu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTheoDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheoDichVu.BackgroundColor = Color.White;
            dgvTheoDichVu.BorderStyle = BorderStyle.FixedSingle;
            dgvTheoDichVu.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle9.ForeColor = Color.White;
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(29, 78, 216);
            dataGridViewCellStyle9.SelectionForeColor = Color.White;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvTheoDichVu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgvTheoDichVu.ColumnHeadersHeight = 34;
            dgvTheoDichVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTheoDichVu.Columns.AddRange(new DataGridViewColumn[] { colTenLoai, colTenDichVu, colSoDon, colSoLuong, colThanhTien });
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = Color.White;
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle10.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle10.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            dgvTheoDichVu.DefaultCellStyle = dataGridViewCellStyle10;
            dgvTheoDichVu.EnableHeadersVisualStyles = false;
            dgvTheoDichVu.GridColor = Color.FromArgb(226, 232, 240);
            dgvTheoDichVu.Location = new Point(14, 28);
            dgvTheoDichVu.MultiSelect = false;
            dgvTheoDichVu.Name = "dgvTheoDichVu";
            dgvTheoDichVu.ReadOnly = true;
            dgvTheoDichVu.RowHeadersVisible = false;
            dgvTheoDichVu.RowTemplate.Height = 30;
            dgvTheoDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTheoDichVu.Size = new Size(650, 442);
            dgvTheoDichVu.TabIndex = 0;
            // 
            // colTenLoai
            // 
            colTenLoai.DataPropertyName = "TenLoai";
            colTenLoai.FillWeight = 125F;
            colTenLoai.HeaderText = "Loại";
            colTenLoai.MinimumWidth = 165;
            colTenLoai.Name = "colTenLoai";
            colTenLoai.ReadOnly = true;
            // 
            // colTenDichVu
            // 
            colTenDichVu.DataPropertyName = "TenDichVu";
            colTenDichVu.FillWeight = 145F;
            colTenDichVu.HeaderText = "Dịch vụ";
            colTenDichVu.MinimumWidth = 185;
            colTenDichVu.Name = "colTenDichVu";
            colTenDichVu.ReadOnly = true;
            // 
            // colSoDon
            // 
            colSoDon.DataPropertyName = "SoDon";
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoDon.DefaultCellStyle = dataGridViewCellStyle11;
            colSoDon.FillWeight = 55F;
            colSoDon.HeaderText = "Số đơn";
            colSoDon.MinimumWidth = 74;
            colSoDon.Name = "colSoDon";
            colSoDon.ReadOnly = true;
            // 
            // colSoLuong
            // 
            colSoLuong.DataPropertyName = "SoLuong";
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle12.Format = "0.#";
            colSoLuong.DefaultCellStyle = dataGridViewCellStyle12;
            colSoLuong.FillWeight = 45F;
            colSoLuong.HeaderText = "SL";
            colSoLuong.MinimumWidth = 50;
            colSoLuong.Name = "colSoLuong";
            colSoLuong.ReadOnly = true;
            // 
            // colThanhTien
            // 
            colThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle13.Format = "N0";
            colThanhTien.DefaultCellStyle = dataGridViewCellStyle13;
            colThanhTien.FillWeight = 85F;
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.MinimumWidth = 106;
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            // 
            // lblTong
            // 
            lblTong.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTong.AutoSize = true;
            lblTong.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTong.ForeColor = Color.FromArgb(220, 38, 38);
            lblTong.Location = new Point(16, 606);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(165, 23);
            lblTong.TabIndex = 9;
            lblTong.Text = "Tổng thực thu: 0 đ";
            // 
            // frmThongKe
            // 
            AcceptButton = btnXem;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            CancelButton = btnThoat;
            ClientSize = new Size(1160, 650);
            Controls.Add(lblTieuDe);
            Controls.Add(lblTuNgay);
            Controls.Add(dtpTuNgay);
            Controls.Add(lblDenNgay);
            Controls.Add(dtpDenNgay);
            Controls.Add(btnXem);
            Controls.Add(btnThoat);
            Controls.Add(grpTheoNgay);
            Controls.Add(grpTheoDichVu);
            Controls.Add(lblTong);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(30, 41, 59);
            MinimumSize = new Size(1060, 560);
            Name = "frmThongKe";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thống kê doanh thu";
            Load += frmThongKe_Load;
            grpTheoNgay.ResumeLayout(false);
            grpTheoNgay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTheoNgay).EndInit();
            grpTheoDichVu.ResumeLayout(false);
            grpTheoDichVu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTheoDichVu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblTuNgay;
        private DateTimePicker dtpTuNgay;
        private Label lblDenNgay;
        private DateTimePicker dtpDenNgay;
        private Button btnXem;
        private Button btnThoat;
        private GroupBox grpTheoNgay;
        private DataGridView dgvTheoNgay;
        private GroupBox grpTheoDichVu;
        private DataGridView dgvTheoDichVu;
        private Label lblTong;
        private DataGridViewTextBoxColumn colNgay;
        private DataGridViewTextBoxColumn colThu;
        private DataGridViewTextBoxColumn colHoan;
        private DataGridViewTextBoxColumn colThucThu;
        private DataGridViewTextBoxColumn colTenLoai;
        private DataGridViewTextBoxColumn colTenDichVu;
        private DataGridViewTextBoxColumn colSoDon;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colThanhTien;
    }
}
