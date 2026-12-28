namespace QuanLyGiatLa.View.Forms
{
    partial class frmChinh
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
            lblTieuDe = new Label();
            grpNghiepVu = new GroupBox();
            btnNhanDo = new Button();
            btnXuLyDon = new Button();
            btnTraDo = new Button();
            btnThongKe = new Button();
            grpDanhMuc = new GroupBox();
            btnLoaiDichVu = new Button();
            btnDichVu = new Button();
            btnKhachHang = new Button();
            btnNhanVien = new Button();
            grpTinhHinh = new GroupBox();
            lblThongKe = new Label();
            btnThoat = new Button();
            grpNghiepVu.SuspendLayout();
            grpDanhMuc.SuspendLayout();
            grpTinhHinh.SuspendLayout();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTieuDe.BackColor = Color.FromArgb(29, 78, 216);
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(880, 52);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ CỬA HÀNG GIẶT LÀ";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpNghiepVu
            // 
            grpNghiepVu.BackColor = Color.White;
            grpNghiepVu.Controls.Add(btnNhanDo);
            grpNghiepVu.Controls.Add(btnXuLyDon);
            grpNghiepVu.Controls.Add(btnTraDo);
            grpNghiepVu.Controls.Add(btnThongKe);
            grpNghiepVu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpNghiepVu.ForeColor = Color.FromArgb(30, 58, 138);
            grpNghiepVu.Location = new Point(24, 68);
            grpNghiepVu.Name = "grpNghiepVu";
            grpNghiepVu.Size = new Size(404, 308);
            grpNghiepVu.TabIndex = 1;
            grpNghiepVu.TabStop = false;
            grpNghiepVu.Text = "Nghiệp vụ hằng ngày";
            // 
            // btnNhanDo
            // 
            btnNhanDo.BackColor = Color.FromArgb(239, 246, 255);
            btnNhanDo.Cursor = Cursors.Hand;
            btnNhanDo.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnNhanDo.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 234, 254);
            btnNhanDo.FlatStyle = FlatStyle.Flat;
            btnNhanDo.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNhanDo.ForeColor = Color.FromArgb(30, 58, 138);
            btnNhanDo.Location = new Point(20, 36);
            btnNhanDo.Name = "btnNhanDo";
            btnNhanDo.Size = new Size(364, 54);
            btnNhanDo.TabIndex = 0;
            btnNhanDo.Text = "Nhận đồ - lập đơn";
            btnNhanDo.UseVisualStyleBackColor = false;
            btnNhanDo.Click += btnNhanDo_Click;
            // 
            // btnXuLyDon
            // 
            btnXuLyDon.BackColor = Color.FromArgb(239, 246, 255);
            btnXuLyDon.Cursor = Cursors.Hand;
            btnXuLyDon.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnXuLyDon.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 234, 254);
            btnXuLyDon.FlatStyle = FlatStyle.Flat;
            btnXuLyDon.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnXuLyDon.ForeColor = Color.FromArgb(30, 58, 138);
            btnXuLyDon.Location = new Point(20, 102);
            btnXuLyDon.Name = "btnXuLyDon";
            btnXuLyDon.Size = new Size(364, 54);
            btnXuLyDon.TabIndex = 1;
            btnXuLyDon.Text = "Theo dõi và xử lý đơn";
            btnXuLyDon.UseVisualStyleBackColor = false;
            btnXuLyDon.Click += btnXuLyDon_Click;
            // 
            // btnTraDo
            // 
            btnTraDo.BackColor = Color.FromArgb(239, 246, 255);
            btnTraDo.Cursor = Cursors.Hand;
            btnTraDo.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnTraDo.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 234, 254);
            btnTraDo.FlatStyle = FlatStyle.Flat;
            btnTraDo.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnTraDo.ForeColor = Color.FromArgb(30, 58, 138);
            btnTraDo.Location = new Point(20, 168);
            btnTraDo.Name = "btnTraDo";
            btnTraDo.Size = new Size(364, 54);
            btnTraDo.TabIndex = 2;
            btnTraDo.Text = "Trả đồ và thu tiền";
            btnTraDo.UseVisualStyleBackColor = false;
            btnTraDo.Click += btnTraDo_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = Color.FromArgb(239, 246, 255);
            btnThongKe.Cursor = Cursors.Hand;
            btnThongKe.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnThongKe.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 234, 254);
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnThongKe.ForeColor = Color.FromArgb(30, 58, 138);
            btnThongKe.Location = new Point(20, 234);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(364, 54);
            btnThongKe.TabIndex = 3;
            btnThongKe.Text = "Thống kê doanh thu";
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // grpDanhMuc
            // 
            grpDanhMuc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpDanhMuc.BackColor = Color.White;
            grpDanhMuc.Controls.Add(btnLoaiDichVu);
            grpDanhMuc.Controls.Add(btnDichVu);
            grpDanhMuc.Controls.Add(btnKhachHang);
            grpDanhMuc.Controls.Add(btnNhanVien);
            grpDanhMuc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpDanhMuc.ForeColor = Color.FromArgb(30, 58, 138);
            grpDanhMuc.Location = new Point(452, 68);
            grpDanhMuc.Name = "grpDanhMuc";
            grpDanhMuc.Size = new Size(404, 308);
            grpDanhMuc.TabIndex = 2;
            grpDanhMuc.TabStop = false;
            grpDanhMuc.Text = "Danh mục";
            // 
            // btnLoaiDichVu
            // 
            btnLoaiDichVu.BackColor = Color.White;
            btnLoaiDichVu.Cursor = Cursors.Hand;
            btnLoaiDichVu.FlatAppearance.BorderColor = Color.FromArgb(191, 219, 254);
            btnLoaiDichVu.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            btnLoaiDichVu.FlatStyle = FlatStyle.Flat;
            btnLoaiDichVu.Font = new Font("Segoe UI", 10.5F);
            btnLoaiDichVu.ForeColor = Color.FromArgb(30, 41, 59);
            btnLoaiDichVu.Location = new Point(20, 36);
            btnLoaiDichVu.Name = "btnLoaiDichVu";
            btnLoaiDichVu.Size = new Size(364, 54);
            btnLoaiDichVu.TabIndex = 0;
            btnLoaiDichVu.Text = "Quản lý loại dịch vụ";
            btnLoaiDichVu.UseVisualStyleBackColor = false;
            btnLoaiDichVu.Click += btnLoaiDichVu_Click;
            // 
            // btnDichVu
            // 
            btnDichVu.BackColor = Color.White;
            btnDichVu.Cursor = Cursors.Hand;
            btnDichVu.FlatAppearance.BorderColor = Color.FromArgb(191, 219, 254);
            btnDichVu.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            btnDichVu.FlatStyle = FlatStyle.Flat;
            btnDichVu.Font = new Font("Segoe UI", 10.5F);
            btnDichVu.ForeColor = Color.FromArgb(30, 41, 59);
            btnDichVu.Location = new Point(20, 102);
            btnDichVu.Name = "btnDichVu";
            btnDichVu.Size = new Size(364, 54);
            btnDichVu.TabIndex = 1;
            btnDichVu.Text = "Quản lý dịch vụ";
            btnDichVu.UseVisualStyleBackColor = false;
            btnDichVu.Click += btnDichVu_Click;
            // 
            // btnKhachHang
            // 
            btnKhachHang.BackColor = Color.White;
            btnKhachHang.Cursor = Cursors.Hand;
            btnKhachHang.FlatAppearance.BorderColor = Color.FromArgb(191, 219, 254);
            btnKhachHang.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            btnKhachHang.FlatStyle = FlatStyle.Flat;
            btnKhachHang.Font = new Font("Segoe UI", 10.5F);
            btnKhachHang.ForeColor = Color.FromArgb(30, 41, 59);
            btnKhachHang.Location = new Point(20, 168);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Size = new Size(364, 54);
            btnKhachHang.TabIndex = 2;
            btnKhachHang.Text = "Quản lý khách hàng";
            btnKhachHang.UseVisualStyleBackColor = false;
            btnKhachHang.Click += btnKhachHang_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.BackColor = Color.White;
            btnNhanVien.Cursor = Cursors.Hand;
            btnNhanVien.FlatAppearance.BorderColor = Color.FromArgb(191, 219, 254);
            btnNhanVien.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.Font = new Font("Segoe UI", 10.5F);
            btnNhanVien.ForeColor = Color.FromArgb(30, 41, 59);
            btnNhanVien.Location = new Point(20, 234);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(364, 54);
            btnNhanVien.TabIndex = 3;
            btnNhanVien.Text = "Quản lý nhân viên";
            btnNhanVien.UseVisualStyleBackColor = false;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // grpTinhHinh
            // 
            grpTinhHinh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpTinhHinh.BackColor = Color.White;
            grpTinhHinh.Controls.Add(lblThongKe);
            grpTinhHinh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpTinhHinh.ForeColor = Color.FromArgb(30, 58, 138);
            grpTinhHinh.Location = new Point(24, 390);
            grpTinhHinh.Name = "grpTinhHinh";
            grpTinhHinh.Size = new Size(656, 122);
            grpTinhHinh.TabIndex = 3;
            grpTinhHinh.TabStop = false;
            grpTinhHinh.Text = "Tình hình đơn giặt";
            // 
            // lblThongKe
            // 
            lblThongKe.AutoSize = true;
            lblThongKe.Font = new Font("Segoe UI", 10.5F);
            lblThongKe.ForeColor = Color.FromArgb(30, 41, 59);
            lblThongKe.Location = new Point(20, 36);
            lblThongKe.Name = "lblThongKe";
            lblThongKe.Size = new Size(216, 19);
            lblThongKe.TabIndex = 0;
            lblThongKe.Text = "Đang kết nối cơ sở dữ liệu...";
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnThoat.BackColor = Color.White;
            btnThoat.Cursor = Cursors.Hand;
            btnThoat.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            btnThoat.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThoat.ForeColor = Color.FromArgb(185, 28, 28);
            btnThoat.Location = new Point(700, 426);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(156, 48);
            btnThoat.TabIndex = 4;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // frmChinh
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            CancelButton = btnThoat;
            ClientSize = new Size(880, 536);
            Controls.Add(lblTieuDe);
            Controls.Add(grpNghiepVu);
            Controls.Add(grpDanhMuc);
            Controls.Add(grpTinhHinh);
            Controls.Add(btnThoat);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(30, 41, 59);
            MinimumSize = new Size(880, 536);
            Name = "frmChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý cửa hàng giặt là";
            Load += frmChinh_Load;
            grpNghiepVu.ResumeLayout(false);
            grpNghiepVu.PerformLayout();
            grpDanhMuc.ResumeLayout(false);
            grpDanhMuc.PerformLayout();
            grpTinhHinh.ResumeLayout(false);
            grpTinhHinh.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpNghiepVu;
        private Button btnNhanDo;
        private Button btnXuLyDon;
        private Button btnTraDo;
        private Button btnThongKe;
        private GroupBox grpDanhMuc;
        private Button btnLoaiDichVu;
        private Button btnDichVu;
        private Button btnKhachHang;
        private Button btnNhanVien;
        private GroupBox grpTinhHinh;
        private Label lblThongKe;
        private Button btnThoat;
    }
}
