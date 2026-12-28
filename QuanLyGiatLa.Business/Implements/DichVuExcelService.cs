using System.ComponentModel.DataAnnotations;
using ClosedXML.Excel;
using QuanLyGiatLa.DataAccess;
using QuanLyGiatLa.DataAccess.Entities;
using QuanLyGiatLa.DataAccess.Utilities;

namespace QuanLyGiatLa.Business.Implements
{
    public sealed class DichVuExcelService : IDichVuExcelService
    {
        private static readonly string[] TieuDe =
            ["Mã dịch vụ", "Tên dịch vụ", "Mã loại", "Đơn vị tính", "Đơn giá", "Số giờ xử lý"];

        private readonly IDichVuDAO dichVuDao;
        private readonly IDichVuService dichVuService;
        private readonly IDataBaseDAO database;

        public DichVuExcelService(IDichVuDAO dichVuDao, IDichVuService dichVuService, IDataBaseDAO database)
        {
            this.dichVuDao = dichVuDao;
            this.dichVuService = dichVuService;
            this.database = database;
        }

        public async Task<int> XuatAsync(string duongDan)
        {
            List<DichVu> ds = await dichVuDao.SearchAsync(null, null);
            await Task.Run(() => GhiFile(duongDan, ds));   // ghi file ở luồng nền, không treo giao diện
            return ds.Count;
        }

        public async Task<KetQuaNhapExcel> NhapAsync(string duongDan)
        {
            List<(int Dong, DichVu DichVu)> ds = await Task.Run(() => DocFile(duongDan));

            int soThem = 0, soCapNhat = 0;
            await database.BeginTransactionAsync();
            try
            {
                foreach ((int dong, DichVu dichVu) in ds)
                {
                    try
                    {
                        if (await dichVuDao.ExistsAsync(dichVu.MaDichVu))
                        {
                            await dichVuService.SuaAsync(dichVu);
                            soCapNhat++;
                        }
                        else
                        {
                            await dichVuService.ThemAsync(dichVu);
                            soThem++;
                        }
                    }
                    catch (Exception ex) when (ex is ValidationException or InvalidOperationException)
                    {
                        throw new ValidationException($"Dòng {dong}: {ex.Message}\nChưa có dòng nào được lưu.");
                    }
                }
                await database.CommitTransactionAsync();
            }
            catch
            {
                await database.RollbackTransactionAsync();
                throw;
            }
            return new KetQuaNhapExcel(soThem, soCapNhat);
        }

        private static void GhiFile(string duongDan, List<DichVu> ds)
        {
            using var workbook = new XLWorkbook();
            IXLWorksheet sheet = workbook.AddWorksheet("DichVu");
            for (int i = 0; i < TieuDe.Length; i++)
                sheet.Cell(1, i + 1).Value = TieuDe[i];
            sheet.Row(1).Style.Font.Bold = true;

            int dong = 2;
            foreach (DichVu d in ds)
            {
                sheet.Cell(dong, 1).Value = d.MaDichVu;
                sheet.Cell(dong, 2).Value = d.TenDichVu;
                sheet.Cell(dong, 3).Value = d.MaLoai;
                sheet.Cell(dong, 4).Value = d.DonViTinh.TenHienThi();
                sheet.Cell(dong, 5).Value = d.DonGia;
                sheet.Cell(dong, 6).Value = d.SoGioXuLy;
                dong++;
            }
            sheet.Column(5).Style.NumberFormat.Format = "#,##0";
            sheet.Columns().AdjustToContents();
            workbook.SaveAs(duongDan);
        }

        // Đọc và kiểm tra kiểu dữ liệu của cả file; liệt kê mọi dòng sai để người dùng sửa một lần.
        private static List<(int Dong, DichVu DichVu)> DocFile(string duongDan)
        {
            using var stream = new FileStream(duongDan, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var workbook = new XLWorkbook(stream);
            IXLWorksheet sheet = workbook.Worksheet(1);

            for (int i = 0; i < TieuDe.Length; i++)
            {
                if (!sheet.Cell(1, i + 1).GetString().Trim().Equals(TieuDe[i], StringComparison.CurrentCultureIgnoreCase))
                    throw new ValidationException("File không đúng mẫu. Dòng 1 phải có các cột: " + string.Join(", ", TieuDe) + ".");
            }

            var ketQua = new List<(int, DichVu)>();
            var loi = new List<string>();
            var daGap = new HashSet<string>();

            foreach (IXLRow row in sheet.RowsUsed().Where(r => r.RowNumber() > 1))
            {
                int dong = row.RowNumber();
                if (Enumerable.Range(1, TieuDe.Length).All(c => string.IsNullOrWhiteSpace(row.Cell(c).GetString())))
                    continue;

                string ma = ChuoiTienIch.ChuanHoaMa(row.Cell(1).GetString());
                string tenDonVi = row.Cell(4).GetString().Trim();
                DonViTinh[] donVi = Enum.GetValues<DonViTinh>()
                    .Where(d => d.TenHienThi().Equals(tenDonVi, StringComparison.CurrentCultureIgnoreCase)).ToArray();

                if (donVi.Length == 0)
                    loi.Add($"Dòng {dong}: đơn vị tính \"{tenDonVi}\" không hợp lệ (Kg, Cái, Bộ, Đôi).");
                else if (!row.Cell(5).TryGetValue(out decimal donGia))
                    loi.Add($"Dòng {dong}: đơn giá phải là số.");
                else if (!row.Cell(6).TryGetValue(out int soGio))
                    loi.Add($"Dòng {dong}: số giờ xử lý phải là số nguyên.");
                else if (!daGap.Add(ma))
                    loi.Add($"Dòng {dong}: mã {ma} bị lặp trong file.");
                else
                    ketQua.Add((dong, new DichVu
                    {
                        MaDichVu = ma,
                        TenDichVu = row.Cell(2).GetString(),
                        MaLoai = row.Cell(3).GetString(),
                        DonViTinh = donVi[0],
                        DonGia = donGia,
                        SoGioXuLy = soGio
                    }));
            }

            if (loi.Count > 0)
                throw new ValidationException(string.Join("\n", loi.Take(10)) + "\nChưa có dòng nào được lưu.");
            if (ketQua.Count == 0)
                throw new ValidationException("File không có dòng dữ liệu nào.");
            return ketQua;
        }
    }
}
