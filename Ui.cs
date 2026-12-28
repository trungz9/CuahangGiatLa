using System.ComponentModel.DataAnnotations;
using System.Drawing.Text;
using System.Globalization;
using System.Text.RegularExpressions;
using QuanLyGiatLa.DataAccess.Entities;
using QuanLyGiatLa.DataAccess.Utilities;

namespace QuanLyGiatLa.View
{
    // Các hàm hiển thị và đọc dữ liệu nhập dùng chung cho mọi form.
    internal static class Ui
    {
        // ---------------- Hộp thoại ----------------

        public static void Loi(Exception ex)
        {
            // Lỗi nghiệp vụ do Business ném ra thì hiện nguyên văn, lỗi khác hiện nguyên nhân gốc.
            string noiDung = ex is ValidationException || ex.GetType() == typeof(InvalidOperationException)
                ? ex.Message
                : "Có lỗi xảy ra: " + ex.GetBaseException().Message;
            MessageBox.Show(noiDung, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ThongBao(string noiDung)
            => MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static bool XacNhan(string noiDung)
            => MessageBox.Show(noiDung, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        // ---------------- Tiền và số ----------------

        public static string Tien(decimal soTien) => soTien.ToString("N0") + " đ";

        // Chấp nhận 150000 hoặc 150.000; từ chối 150.5 thay vì hiểu nhầm thành 1505.
        public static decimal DocTien(string chuoi, string tenTruong)
        {
            chuoi = chuoi.Trim();
            if (!Regex.IsMatch(chuoi, @"^(\d+|\d{1,3}(\.\d{3})+)$")
                || !decimal.TryParse(chuoi.Replace(".", ""), NumberStyles.None, CultureInfo.InvariantCulture, out decimal so))
                throw new ValidationException($"{tenTruong} phải là số, ví dụ 150000 hoặc 150.000.");
            return so;
        }

        public static int DocSoNguyen(string chuoi, string tenTruong)
        {
            if (!int.TryParse(chuoi.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int so))
                throw new ValidationException($"{tenTruong} phải là số nguyên lớn hơn 0.");
            return so;
        }

        // ---------------- ComboBox ----------------

        public static void NapCombo<T>(ComboBox cbo, List<T> ds, string cotHienThi, string cotMa)
        {
            cbo.DisplayMember = cotHienThi;
            cbo.ValueMember = cotMa;
            cbo.DataSource = ds;
            cbo.SelectedIndex = -1;
        }

        public static void NapComboEnum<T>(ComboBox cbo) where T : struct, Enum
        {
            NapCombo(cbo, Enum.GetValues<T>().Select(g => new MucChon<T>(g, g.TenHienThi())).ToList(),
                nameof(MucChon<T>.HienThi), nameof(MucChon<T>.GiaTri));
        }

        // ---------------- DataGridView ----------------

        public static void ThietLapLuoi(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = false;   // chỉ hiện các cột khai báo trong Designer
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 34;
            dgv.RowTemplate.Height = 30;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(29, 78, 216);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(29, 78, 216);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font(dgv.Font.FontFamily, 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.CellFormatting += (_, e) =>
            {
                string? chu = e.Value switch
                {
                    Enum giaTri => giaTri.TenHienThi(),
                    LoaiDichVu loai => loai.TenLoai,
                    DichVu dichVu => dichVu.TenDichVu,
                    KhachHang khach => khach.HoTen,
                    NhanVien nhanVien => nhanVien.HoTen,
                    _ => null
                };
                if (chu != null)
                {
                    e.Value = chu;
                    e.FormattingApplied = true;
                }
            };
        }

        public static T? DongChon<T>(DataGridView dgv) where T : class
            => dgv.SelectedRows.Count > 0 ? dgv.SelectedRows[0].DataBoundItem as T : null;

        public static void BoChon(DataGridView dgv)
        {
            dgv.CurrentCell = null;
            dgv.ClearSelection();
        }

        // Chọn lại dòng thỏa điều kiện sau khi nạp lại lưới; không có thì bỏ chọn.
        public static void ChonLai<T>(DataGridView dgv, Func<T, bool> dieuKien)
        {
            BoChon(dgv);
            foreach (DataGridViewRow dong in dgv.Rows)
            {
                if (dong.DataBoundItem is T muc && dieuKien(muc))
                {
                    dgv.CurrentCell = dong.Cells[0];
                    dong.Selected = true;
                    return;
                }
            }
        }

        // ---------------- Biểu tượng nút ----------------

        public static void BieuTuong(Button btn, BieuTuongNut loai)
        {
            (string kyTu, Color mauMacDinh) = loai switch
            {
                BieuTuongNut.Moi => ("\uE7C3", Color.FromArgb(37, 99, 235)),
                BieuTuongNut.Them => ("\uE710", Color.FromArgb(22, 163, 74)),
                BieuTuongNut.Sua => ("\uE70F", Color.FromArgb(217, 119, 6)),
                BieuTuongNut.Xoa => ("\uE711", Color.FromArgb(220, 38, 38)),
                BieuTuongNut.Thoat => ("\uE7E8", Color.FromArgb(220, 38, 38)),
                BieuTuongNut.Nhap => ("\uE8B5", Color.FromArgb(22, 163, 74)),
                BieuTuongNut.Xuat => ("\uEDE1", Color.FromArgb(22, 163, 74)),
                BieuTuongNut.Xong => ("\uE73E", Color.FromArgb(22, 163, 74)),
                _ => ("\uE768", Color.FromArgb(37, 99, 235))
            };

            bool nutNenDam = btn.ForeColor == Color.White;
            Color mau = nutNenDam ? Color.White : mauMacDinh;

            int canh = btn.LogicalToDeviceUnits(18);
            var anh = new Bitmap(canh, canh);
            using (Graphics g = Graphics.FromImage(anh))
            using (var font = new Font("Segoe MDL2 Assets", canh * 0.85f, GraphicsUnit.Pixel))
            using (var co = new SolidBrush(mau))
            using (var canGiua = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                g.DrawString(kyTu, font, co, new RectangleF(0, 0, canh, canh), canGiua);
            }
            btn.Image = anh;
            btn.TextImageRelation = TextImageRelation.ImageBeforeText;

            if (nutNenDam)
            {
                Color mauNenGoc = btn.BackColor;
                void CapNhatNen() => btn.BackColor = btn.Enabled ? mauNenGoc : Color.FromArgb(148, 163, 184);
                btn.EnabledChanged += (_, _) => CapNhatNen();
                CapNhatNen();
            }
        }
    }

    internal enum BieuTuongNut { Moi, Them, Sua, Xoa, Thoat, Nhap, Xuat, Xong, BatDau }

    // Một mục trong ComboBox enum: giữ giá trị gốc và chữ hiển thị.
    internal sealed record MucChon<T>(T GiaTri, string HienThi);
}
