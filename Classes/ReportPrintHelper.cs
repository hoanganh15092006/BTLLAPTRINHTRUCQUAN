using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace QLBanMayViTinh.Classes
{
    public static class ReportPrintHelper
    {
        public static void PreviewHoaDon(string maHDB, IWin32Window owner = null)
        {
            if (string.IsNullOrWhiteSpace(maHDB))
            {
                MessageBox.Show("Mã hóa đơn không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDocument pd = CreateHoaDonPrintDocument(maHDB);
            if (pd == null) return;

            using (PrintPreviewDialog ppd = new PrintPreviewDialog())
            {
                ppd.Document = pd;
                ppd.WindowState = FormWindowState.Maximized;
                ppd.Text = "Xem Trước Bản In Hóa Đơn - " + maHDB;
                if (owner != null) ppd.ShowDialog(owner);
                else ppd.ShowDialog();
            }
        }

        public static void ExportHoaDonPDF(string maHDB, IWin32Window owner = null)
        {
            if (string.IsNullOrWhiteSpace(maHDB))
            {
                MessageBox.Show("Mã hóa đơn không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Tài liệu PDF (*.pdf)|*.pdf";
                sfd.FileName = "HoaDon_" + maHDB + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";
                sfd.Title = "Lưu Hóa Đơn Dạng Tệp PDF";

                if (sfd.ShowDialog(owner) != DialogResult.OK) return;

                PrintDocument pd = CreateHoaDonPrintDocument(maHDB);
                if (pd == null) return;

                bool hasPdfPrinter = false;
                foreach (string printer in PrinterSettings.InstalledPrinters)
                {
                    if (printer.IndexOf("PDF", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        pd.PrinterSettings.PrinterName = printer;
                        hasPdfPrinter = true;
                        break;
                    }
                }

                if (!hasPdfPrinter)
                {
                    MessageBox.Show("Không tìm thấy máy in ảo Microsoft Print to PDF trên máy tính. Hệ thống sẽ mở hộp thoại In để bạn chọn máy in.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    using (PrintDialog pdiag = new PrintDialog())
                    {
                        pdiag.Document = pd;
                        if (pdiag.ShowDialog(owner) == DialogResult.OK) pd.Print();
                    }
                    return;
                }

                pd.PrinterSettings.PrintToFile = true;
                pd.PrinterSettings.PrintFileName = sfd.FileName;

                try
                {
                    pd.Print();
                    if (File.Exists(sfd.FileName))
                    {
                        DialogResult dr = MessageBox.Show(
                            "Xuất hóa đơn ra file PDF thành công!\n\nĐường dẫn: " + sfd.FileName + "\n\nBạn có muốn mở tệp PDF ngay bây giờ không?",
                            "Xuất PDF Hoàn Tất", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (dr == DialogResult.Yes)
                        {
                            Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xuất file PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static PrintDocument CreateHoaDonPrintDocument(string maHDB)
        {
            string sqlMaster = string.Format(@"
                SELECT h.MaHDB, h.NgayBan, h.TongTien,
                       nv.TenNV,
                       kh.TenKhach, kh.DiaChi, kh.DienThoai
                FROM HoaDonBan h
                LEFT JOIN NhanVien nv ON h.MaNV = nv.MaNV
                LEFT JOIN KhachHang kh ON h.MaKhach = kh.MaKhach
                WHERE h.MaHDB = N'{0}'", maHDB.Replace("'", "''"));

            DataTable dtMaster = Functions.GetDataToTable(sqlMaster);
            if (dtMaster == null || dtMaster.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy thông tin của hóa đơn " + maHDB, "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            DataRow rMaster = dtMaster.Rows[0];

            string sqlDetail = string.Format(@"
                SELECT ct.MaMayVT, m.TenMayVT, ct.SoLuong, ct.DonGia, ct.ThanhTien
                FROM ChiTietHDB ct
                LEFT JOIN MayViTinh m ON ct.MaMayVT = m.MaMayVT
                WHERE ct.MaHDB = N'{0}'", maHDB.Replace("'", "''"));

            DataTable dtDetail = Functions.GetDataToTable(sqlDetail);

            PrintDocument pd = new PrintDocument();
            pd.DocumentName = "HoaDonBan_" + maHDB;
            pd.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
            pd.DefaultPageSettings.Margins = new Margins(45, 45, 45, 45);

            pd.PrintPage += (sender, ev) =>
            {
                Graphics g = ev.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                int left = ev.MarginBounds.Left;
                int top = ev.MarginBounds.Top;
                int right = ev.MarginBounds.Right;
                int width = ev.MarginBounds.Width;

                using (Font fontShopName = new Font("Segoe UI", 13, FontStyle.Bold))
                using (Font fontShopInfo = new Font("Segoe UI", 9, FontStyle.Regular))
                using (Font fontTitle = new Font("Segoe UI", 18, FontStyle.Bold))
                using (Font fontSubTitle = new Font("Segoe UI", 10, FontStyle.Italic))
                using (Font fontBold = new Font("Segoe UI", 10, FontStyle.Bold))
                using (Font fontRegular = new Font("Segoe UI", 9.5f, FontStyle.Regular))
                using (Font fontTableHead = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                using (Font fontSmall = new Font("Segoe UI", 8.5f, FontStyle.Italic))
                using (Brush brushDark = new SolidBrush(Color.FromArgb(30, 41, 59)))
                using (Brush brushMuted = new SolidBrush(Color.FromArgb(100, 116, 139)))
                using (Pen penBorder = new Pen(Color.FromArgb(203, 213, 225), 1))
                using (Pen penDark = new Pen(Color.FromArgb(30, 41, 59), 2))
                {
                    int y = top;

                    g.DrawString("CỬA HÀNG MÁY VI TÍNH VIỆT - ANH (QLBanMayViTinh)", fontShopName, brushDark, left, y);
                    y += 24;
                    g.DrawString("Địa chỉ: 54 Phố Triều Khúc, Thanh Xuân Nam, Hà Nội | Hotline: 0988.123.456", fontShopInfo, brushMuted, left, y);
                    y += 18;
                    g.DrawString("Website: https://qlbanmayvitinh.vn | Email: lienhe@qlbanmayvitinh.vn", fontShopInfo, brushMuted, left, y);
                    y += 22;

                    g.DrawLine(penDark, left, y, right, y);
                    y += 18;

                    string title = "HÓA ĐƠN BÁN HÀNG";
                    SizeF titleSize = g.MeasureString(title, fontTitle);
                    g.DrawString(title, fontTitle, brushDark, left + (width - titleSize.Width) / 2, y);
                    y += 32;

                    string subtitle = "(Phiếu xuất kho kiêm bảo hành chính hãng máy vi tính)";
                    SizeF subSize = g.MeasureString(subtitle, fontSubTitle);
                    g.DrawString(subtitle, fontSubTitle, brushMuted, left + (width - subSize.Width) / 2, y);
                    y += 28;

                    int colHalf = width / 2;

                    DateTime ngayBan = Convert.ToDateTime(rMaster["NgayBan"]);
                    g.DrawString("Số hóa đơn: ", fontBold, brushDark, left, y);
                    g.DrawString(rMaster["MaHDB"].ToString(), fontRegular, brushDark, left + 90, y);

                    g.DrawString("Khách hàng: ", fontBold, brushDark, left + colHalf, y);
                    g.DrawString(rMaster["TenKhach"] != DBNull.Value ? rMaster["TenKhach"].ToString() : "Khách lẻ", fontRegular, brushDark, left + colHalf + 95, y);
                    y += 22;

                    g.DrawString("Ngày lập: ", fontBold, brushDark, left, y);
                    g.DrawString(ngayBan.ToString("dd/MM/yyyy HH:mm"), fontRegular, brushDark, left + 90, y);

                    g.DrawString("Điện thoại: ", fontBold, brushDark, left + colHalf, y);
                    g.DrawString(rMaster["DienThoai"] != DBNull.Value ? rMaster["DienThoai"].ToString() : "-", fontRegular, brushDark, left + colHalf + 95, y);
                    y += 22;

                    g.DrawString("Nhân viên: ", fontBold, brushDark, left, y);
                    g.DrawString(rMaster["TenNV"] != DBNull.Value ? rMaster["TenNV"].ToString() : "-", fontRegular, brushDark, left + 90, y);

                    g.DrawString("Địa chỉ: ", fontBold, brushDark, left + colHalf, y);
                    g.DrawString(rMaster["DiaChi"] != DBNull.Value ? rMaster["DiaChi"].ToString() : "-", fontRegular, brushDark, left + colHalf + 95, y);
                    y += 30;

                    int colSttW = 45;
                    int colMaW = 85;
                    int colSlW = 60;
                    int colGiaW = 110;
                    int colTienW = 120;
                    int colTenW = width - colSttW - colMaW - colSlW - colGiaW - colTienW;

                    int xStt = left;
                    int xMa = xStt + colSttW;
                    int xTen = xMa + colMaW;
                    int xSl = xTen + colTenW;
                    int xGia = xSl + colSlW;
                    int xTien = xGia + colGiaW;

                    int headerH = 30;
                    Rectangle headRect = new Rectangle(left, y, width, headerH);
                    using (Brush headBg = new SolidBrush(Color.FromArgb(241, 245, 249)))
                    {
                        g.FillRectangle(headBg, headRect);
                    }
                    g.DrawRectangle(penBorder, headRect);

                    StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    StringFormat sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
                    StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

                    g.DrawString("STT", fontTableHead, brushDark, new RectangleF(xStt, y, colSttW, headerH), sfCenter);
                    g.DrawString("Mã Hàng", fontTableHead, brushDark, new RectangleF(xMa, y, colMaW, headerH), sfCenter);
                    g.DrawString("Tên Mặt Hàng Máy Tính", fontTableHead, brushDark, new RectangleF(xTen + 6, y, colTenW - 12, headerH), sfLeft);
                    g.DrawString("SL", fontTableHead, brushDark, new RectangleF(xSl, y, colSlW, headerH), sfCenter);
                    g.DrawString("Đơn Giá (VNĐ)", fontTableHead, brushDark, new RectangleF(xGia - 6, y, colGiaW, headerH), sfRight);
                    g.DrawString("Thành Tiền (VNĐ)", fontTableHead, brushDark, new RectangleF(xTien - 6, y, colTienW, headerH), sfRight);
                    y += headerH;

                    int stt = 1;
                    int totalSl = 0;
                    decimal totalTien = 0;

                    if (dtDetail != null)
                    {
                        foreach (DataRow row in dtDetail.Rows)
                        {
                            int sl = Convert.ToInt32(row["SoLuong"]);
                            decimal gia = Convert.ToDecimal(row["DonGia"]);
                            decimal tt = Convert.ToDecimal(row["ThanhTien"]);

                            totalSl += sl;
                            totalTien += tt;

                            string tenHang = row["TenMayVT"] != DBNull.Value ? row["TenMayVT"].ToString() : "";
                            SizeF szTen = g.MeasureString(tenHang, fontRegular, colTenW - 12);
                            int rowH = Math.Max(28, (int)Math.Ceiling(szTen.Height) + 8);

                            Rectangle rowRect = new Rectangle(left, y, width, rowH);
                            if (stt % 2 == 0)
                            {
                                using (Brush altBg = new SolidBrush(Color.FromArgb(248, 250, 252)))
                                {
                                    g.FillRectangle(altBg, rowRect);
                                }
                            }
                            g.DrawRectangle(penBorder, rowRect);

                            g.DrawString(stt.ToString(), fontRegular, brushDark, new RectangleF(xStt, y, colSttW, rowH), sfCenter);
                            g.DrawString(row["MaMayVT"].ToString(), fontRegular, brushDark, new RectangleF(xMa, y, colMaW, rowH), sfCenter);
                            g.DrawString(tenHang, fontRegular, brushDark, new RectangleF(xTen + 6, y, colTenW - 12, rowH), sfLeft);
                            g.DrawString(sl.ToString(), fontRegular, brushDark, new RectangleF(xSl, y, colSlW, rowH), sfCenter);
                            g.DrawString(string.Format("{0:N0}", gia), fontRegular, brushDark, new RectangleF(xGia - 6, y, colGiaW, rowH), sfRight);
                            g.DrawString(string.Format("{0:N0}", tt), fontRegular, brushDark, new RectangleF(xTien - 6, y, colTienW, rowH), sfRight);

                            y += rowH;
                            stt++;
                        }
                    }

                    Rectangle sumRect = new Rectangle(left, y, width, 32);
                    using (Brush sumBg = new SolidBrush(Color.FromArgb(241, 245, 249)))
                    {
                        g.FillRectangle(sumBg, sumRect);
                    }
                    g.DrawRectangle(penBorder, sumRect);

                    g.DrawString("TỔNG CỘNG:", fontBold, brushDark, new RectangleF(xTen + 6, y, colTenW - 12, 32), sfRight);
                    g.DrawString(totalSl.ToString(), fontBold, brushDark, new RectangleF(xSl, y, colSlW, 32), sfCenter);
                    g.DrawString(string.Format("{0:N0} VNĐ", totalTien), fontBold, brushDark, new RectangleF(xTien - 6, y, colTienW, 32), sfRight);
                    y += 40;

                    string tienChu = Functions.ChuyenSoSangChu((double)totalTien);
                    g.DrawString("Số tiền viết bằng chữ: ", fontBold, brushDark, left, y);
                    g.DrawString(tienChu, fontSubTitle, brushDark, left + 145, y);
                    y += 24;

                    g.DrawString("Ghi chú: Quý khách vui lòng giữ lại hóa đơn để làm thủ tục đổi trả hoặc bảo hành linh kiện chính hãng.", fontSmall, brushMuted, left, y);
                    y += 35;

                    int sigBoxW = width / 2;
                    StringFormat sfSigHead = new StringFormat { Alignment = StringAlignment.Center };

                    g.DrawString("NGƯỜI MUA HÀNG", fontBold, brushDark, new RectangleF(left, y, sigBoxW, 20), sfSigHead);
                    g.DrawString("NGƯỜI LẬP HÓA ĐƠN", fontBold, brushDark, new RectangleF(left + sigBoxW, y, sigBoxW, 20), sfSigHead);
                    y += 18;

                    g.DrawString("(Ký, ghi rõ họ tên)", fontSmall, brushMuted, new RectangleF(left, y, sigBoxW, 16), sfSigHead);
                    g.DrawString("(Ký, đóng dấu)", fontSmall, brushMuted, new RectangleF(left + sigBoxW, y, sigBoxW, 16), sfSigHead);
                    y += 70;

                    g.DrawString(rMaster["TenKhach"] != DBNull.Value ? rMaster["TenKhach"].ToString() : "", fontBold, brushDark, new RectangleF(left, y, sigBoxW, 20), sfSigHead);
                    g.DrawString(rMaster["TenNV"] != DBNull.Value ? rMaster["TenNV"].ToString() : "", fontBold, brushDark, new RectangleF(left + sigBoxW, y, sigBoxW, 20), sfSigHead);
                }

                ev.HasMorePages = false;
            };

            return pd;
        }

        public static void PreviewBaoCao(string tieuDe, DataTable dt, string thongKeTongHop, IWin32Window owner = null)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu báo cáo để hiển thị!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDocument pd = CreateBaoCaoPrintDocument(tieuDe, dt, thongKeTongHop);
            if (pd == null) return;

            using (PrintPreviewDialog ppd = new PrintPreviewDialog())
            {
                ppd.Document = pd;
                ppd.WindowState = FormWindowState.Maximized;
                ppd.Text = "Xem Trước Bản In Báo Cáo Thống Kê";
                if (owner != null) ppd.ShowDialog(owner);
                else ppd.ShowDialog();
            }
        }

        public static void ExportBaoCaoPDF(string tieuDe, DataTable dt, string thongKeTongHop, IWin32Window owner = null)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu báo cáo để xuất PDF!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Tài liệu PDF (*.pdf)|*.pdf";
                sfd.FileName = "BaoCao_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";
                sfd.Title = "Lưu Báo Cáo Thống Kê Dạng Tệp PDF";

                if (sfd.ShowDialog(owner) != DialogResult.OK) return;

                PrintDocument pd = CreateBaoCaoPrintDocument(tieuDe, dt, thongKeTongHop);
                if (pd == null) return;

                bool hasPdfPrinter = false;
                foreach (string printer in PrinterSettings.InstalledPrinters)
                {
                    if (printer.IndexOf("PDF", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        pd.PrinterSettings.PrinterName = printer;
                        hasPdfPrinter = true;
                        break;
                    }
                }

                if (!hasPdfPrinter)
                {
                    MessageBox.Show("Không tìm thấy máy in ảo Microsoft Print to PDF. Hệ thống sẽ mở hộp thoại In để bạn chọn máy in.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    using (PrintDialog pdiag = new PrintDialog())
                    {
                        pdiag.Document = pd;
                        if (pdiag.ShowDialog(owner) == DialogResult.OK) pd.Print();
                    }
                    return;
                }

                pd.PrinterSettings.PrintToFile = true;
                pd.PrinterSettings.PrintFileName = sfd.FileName;

                try
                {
                    pd.Print();
                    if (File.Exists(sfd.FileName))
                    {
                        DialogResult dr = MessageBox.Show(
                            "Xuất báo cáo thống kê ra file PDF thành công!\n\nĐường dẫn: " + sfd.FileName + "\n\nBạn có muốn mở tệp PDF ngay bây giờ không?",
                            "Xuất PDF Hoàn Tất", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (dr == DialogResult.Yes)
                        {
                            Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xuất file PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string GetVietnameseHeader(string colName)
        {
            switch (colName)
            {
                case "MaMayVT": return "Mã Máy";
                case "TenMayVT": return "Tên Máy Vi Tính";
                case "TenLoai": return "Loại Máy";
                case "TenHangSX": return "Hãng Sản Xuất";
                case "SoLuong": return "Số Lượng";
                case "GiaNhap": return "Giá Nhập (VNĐ)";
                case "GiaBan": return "Giá Bán (VNĐ)";
                case "TongGiaTriTon": return "Tổng Giá Trị (VNĐ)";
                case "MaHDB": return "Mã HĐB";
                case "MaHDN": return "Mã HĐN";
                case "NgayBan": return "Ngày Bán";
                case "NgayNhap": return "Ngày Nhập";
                case "MaNV": return "Mã NV";
                case "TenNV": return "Nhân Viên";
                case "MaKhach": return "Mã KH";
                case "TenKhach": return "Khách Hàng";
                case "MaNCC": return "Mã NCC";
                case "TenNCC": return "Nhà Cung Cấp";
                case "DonGia": return "Đơn Giá (VNĐ)";
                case "ThanhTien": return "Thành Tiền (VNĐ)";
                case "DienThoai": return "Điện Thoại";
                case "SoHoaDonDaBan": return "Số Hóa Đơn";
                case "TongSoMayBan": return "Tổng Máy Bán";
                case "TongDoanhThu": return "Tổng Doanh Thu (VNĐ)";
                default: return colName;
            }
        }

        private static int GetColumnWeight(string colName)
        {
            switch (colName)
            {
                case "TenMayVT": return 28;
                case "TenLoai": return 14;
                case "TenHangSX": return 14;
                case "TenKhach": return 14;
                case "TenNCC": return 14;
                case "TenNV": return 13;
                case "TongGiaTriTon": return 13;
                case "TongDoanhThu": return 13;
                case "ThanhTien": return 12;
                case "GiaNhap": return 11;
                case "GiaBan": return 11;
                case "DonGia": return 11;
                case "NgayBan": return 10;
                case "NgayNhap": return 10;
                case "DienThoai": return 10;
                case "MaMayVT": return 7;
                case "MaHDB": return 7;
                case "MaHDN": return 7;
                case "MaNV": return 6;
                case "SoLuong": return 6;
                case "SoHoaDonDaBan": return 7;
                case "TongSoMayBan": return 7;
                default: return 10;
            }
        }

        private static string FormatCellText(object val)
        {
            if (val == null || val == DBNull.Value) return "";
            if (val is decimal || val is double || val is float)
                return string.Format("{0:N0}", val);
            if (val is int || val is long)
                return string.Format("{0:N0}", val);
            if (val is DateTime)
                return ((DateTime)val).ToString("dd/MM/yyyy");
            return val.ToString();
        }

        private static PrintDocument CreateBaoCaoPrintDocument(string tieuDe, DataTable dt, string thongKeTongHop)
        {
            PrintDocument pd = new PrintDocument();
            pd.DocumentName = "BaoCaoThongKe_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            pd.DefaultPageSettings.Landscape = true;
            pd.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
            pd.DefaultPageSettings.Margins = new Margins(35, 35, 35, 35);

            int currentRow = 0;
            int pageNumber = 1;

            pd.BeginPrint += (s, ev) =>
            {
                currentRow = 0;
                pageNumber = 1;
            };

            pd.PrintPage += (sender, ev) =>
            {
                Graphics g = ev.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                int left = ev.MarginBounds.Left;
                int top = ev.MarginBounds.Top;
                int right = ev.MarginBounds.Right;
                int width = ev.MarginBounds.Width;
                int bottom = ev.MarginBounds.Bottom;

                using (Font fontShopName = new Font("Segoe UI", 12, FontStyle.Bold))
                using (Font fontShopInfo = new Font("Segoe UI", 8.5f, FontStyle.Regular))
                using (Font fontTitle = new Font("Segoe UI", 16, FontStyle.Bold))
                using (Font fontHead = new Font("Segoe UI", 9, FontStyle.Bold))
                using (Font fontRegular = new Font("Segoe UI", 8.5f, FontStyle.Regular))
                using (Font fontBold = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (Font fontSmall = new Font("Segoe UI", 8, FontStyle.Italic))
                using (Brush brushDark = new SolidBrush(Color.FromArgb(30, 41, 59)))
                using (Brush brushMuted = new SolidBrush(Color.FromArgb(100, 116, 139)))
                using (Pen penBorder = new Pen(Color.FromArgb(203, 213, 225), 1))
                using (Pen penDark = new Pen(Color.FromArgb(30, 41, 59), 2))
                {
                    int y = top;

                    if (pageNumber == 1)
                    {
                        g.DrawString("CỬA HÀNG MÁY VI TÍNH VIỆT - ANH (QLBanMayViTinh)", fontShopName, brushDark, left, y);
                        y += 20;
                        g.DrawString("Địa chỉ: 54 Triều Khúc, Thanh Xuân, Hà Nội | Hotline: 0988.123.456", fontShopInfo, brushMuted, left, y);
                        y += 18;
                        g.DrawLine(penDark, left, y, right, y);
                        y += 14;

                        SizeF titleSize = g.MeasureString(tieuDe.ToUpper(), fontTitle);
                        g.DrawString(tieuDe.ToUpper(), fontTitle, brushDark, left + (width - titleSize.Width) / 2, y);
                        y += 26;

                        string thoiGianIn = "Thời điểm lập báo cáo: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                        SizeF timeSize = g.MeasureString(thoiGianIn, fontSmall);
                        g.DrawString(thoiGianIn, fontSmall, brushMuted, left + (width - timeSize.Width) / 2, y);
                        y += 20;
                    }

                    int visibleCols = Math.Min(dt.Columns.Count, 9);

                    int totalWeight = 0;
                    for (int c = 0; c < visibleCols; c++)
                    {
                        totalWeight += GetColumnWeight(dt.Columns[c].ColumnName);
                    }

                    int[] colWidths = new int[visibleCols];
                    int[] colX = new int[visibleCols];
                    int currentX = left;
                    int allocatedW = 0;

                    for (int c = 0; c < visibleCols; c++)
                    {
                        colX[c] = currentX;
                        int w = (c == visibleCols - 1) ? (width - allocatedW) : (int)((long)width * GetColumnWeight(dt.Columns[c].ColumnName) / totalWeight);
                        colWidths[c] = w;
                        allocatedW += w;
                        currentX += w;
                    }

                    int headerH = 30;
                    Rectangle headRect = new Rectangle(left, y, width, headerH);
                    using (Brush headBg = new SolidBrush(Color.FromArgb(241, 245, 249)))
                    {
                        g.FillRectangle(headBg, headRect);
                    }
                    g.DrawRectangle(penBorder, headRect);

                    StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    StringFormat sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
                    StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

                    for (int c = 0; c < visibleCols; c++)
                    {
                        int x = colX[c];
                        int w = colWidths[c];
                        string colName = dt.Columns[c].ColumnName;
                        string viHeader = GetVietnameseHeader(colName);
                        g.DrawString(viHeader, fontHead, brushDark, new RectangleF(x, y, w, headerH), sfCenter);
                    }
                    y += headerH;

                    while (currentRow < dt.Rows.Count)
                    {
                        DataRow row = dt.Rows[currentRow];

                        float maxCellH = 18f;
                        for (int c = 0; c < visibleCols; c++)
                        {
                            string text = FormatCellText(row[c]);
                            int innerW = colWidths[c] - 10;
                            if (innerW > 15)
                            {
                                SizeF sz = g.MeasureString(text, fontRegular, innerW);
                                if (sz.Height > maxCellH) maxCellH = sz.Height;
                            }
                        }

                        int rowH = (int)Math.Ceiling(maxCellH) + 10;
                        rowH = Math.Max(28, rowH);

                        if (y + rowH + 80 > bottom)
                        {
                            ev.HasMorePages = true;
                            pageNumber++;
                            return;
                        }

                        Rectangle rowRect = new Rectangle(left, y, width, rowH);
                        if (currentRow % 2 == 1)
                        {
                            using (Brush altBg = new SolidBrush(Color.FromArgb(248, 250, 252)))
                            {
                                g.FillRectangle(altBg, rowRect);
                            }
                        }
                        g.DrawRectangle(penBorder, rowRect);

                        for (int c = 0; c < visibleCols; c++)
                        {
                            int x = colX[c];
                            int w = colWidths[c];
                            object val = row[c];
                            string text = FormatCellText(val);

                            RectangleF cellRect = new RectangleF(x + 5, y + 2, w - 10, rowH - 4);

                            if (val is decimal || val is double || val is float)
                            {
                                g.DrawString(text, fontRegular, brushDark, cellRect, sfRight);
                            }
                            else if (val is int || val is long)
                            {
                                string cName = dt.Columns[c].ColumnName;
                                if (cName.IndexOf("Gia", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    cName.IndexOf("Tien", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    cName.IndexOf("DoanhThu", StringComparison.OrdinalIgnoreCase) >= 0)
                                {
                                    g.DrawString(text, fontRegular, brushDark, cellRect, sfRight);
                                }
                                else
                                {
                                    g.DrawString(text, fontRegular, brushDark, cellRect, sfCenter);
                                }
                            }
                            else if (val is DateTime)
                            {
                                g.DrawString(text, fontRegular, brushDark, cellRect, sfCenter);
                            }
                            else
                            {
                                string cName = dt.Columns[c].ColumnName;
                                if (cName.StartsWith("Ma", StringComparison.OrdinalIgnoreCase))
                                {
                                    g.DrawString(text, fontRegular, brushDark, cellRect, sfCenter);
                                }
                                else
                                {
                                    g.DrawString(text, fontRegular, brushDark, cellRect, sfLeft);
                                }
                            }
                        }

                        y += rowH;
                        currentRow++;
                    }

                    if (!string.IsNullOrEmpty(thongKeTongHop))
                    {
                        y += 10;
                        Rectangle sumRect = new Rectangle(left, y, width, 30);
                        using (Brush sumBg = new SolidBrush(Color.FromArgb(241, 245, 249)))
                        {
                            g.FillRectangle(sumBg, sumRect);
                        }
                        g.DrawRectangle(penBorder, sumRect);
                        g.DrawString(thongKeTongHop, fontBold, brushDark, new RectangleF(left + 8, y, width - 16, 30), sfLeft);
                        y += 40;
                    }

                    int sigW = width / 3;
                    g.DrawString("NGƯỜI LẬP BIỂU", fontHead, brushDark, new RectangleF(left, y, sigW, 18), sfCenter);
                    g.DrawString("KẾ TOÁN TRƯỞNG", fontHead, brushDark, new RectangleF(left + sigW, y, sigW, 18), sfCenter);
                    g.DrawString("GIÁM ĐỐC CỬA HÀNG", fontHead, brushDark, new RectangleF(left + sigW * 2, y, sigW, 18), sfCenter);
                    y += 18;

                    g.DrawString("(Ký, ghi rõ họ tên)", fontSmall, brushMuted, new RectangleF(left, y, sigW, 16), sfCenter);
                    g.DrawString("(Ký, ghi rõ họ tên)", fontSmall, brushMuted, new RectangleF(left + sigW, y, sigW, 16), sfCenter);
                    g.DrawString("(Ký, đóng dấu)", fontSmall, brushMuted, new RectangleF(left + sigW * 2, y, sigW, 16), sfCenter);

                    string pageStr = "Trang " + pageNumber;
                    g.DrawString(pageStr, fontSmall, brushMuted, new RectangleF(left, bottom - 15, width, 15), sfRight);
                }

                ev.HasMorePages = false;
            };

            return pd;
        }
    }
}
